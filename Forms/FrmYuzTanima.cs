using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace SporSalonuTakip
{
    /// <summary>
    /// Kamera ile yüz tanıma. İki şekilde açılır:
    ///   new FrmYuzTanima(uyeId) -> o üyenin yüzünden 10 fotoğraf alıp kaydeder
    ///   new FrmYuzTanima()      -> kameradaki yüzü tanır, durumunu gösterir ve girişini kaydeder
    /// </summary>
    public partial class FrmYuzTanima : Form
    {
        const int OrnekSayisi = 10;   // kayıtta alınacak fotoğraf sayısı
        const double Esik = 85;       // tanıma mesafesi bundan küçükse "tanındı" (küçük = daha benzer)

        readonly int uyeId;
        VideoCapture kamera;
        CascadeClassifier yuzBulucu;  // resimde yüzün yerini bulur (Haar Cascade)
        LBPHFaceRecognizer tanima;    // yüzün kime ait olduğunu bulur (LBPH)
        List<byte[]> ornekler = new List<byte[]>();
        int sonGirisUye;              // aynı kişiyi her karede tekrar kaydetmemek için
        DateTime sonGirisZamani;

        public FrmYuzTanima(int uyeId = 0)
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            this.uyeId = uyeId;
            if (uyeId > 0) Text = "Yüz Kaydı";
            Disposed += (s, e) => kamera?.Dispose(); // form kapanınca kamerayı bırak
        }

        private void FrmYuzTanima_Load(object sender, EventArgs e)
        {
            try
            {
                yuzBulucu = new CascadeClassifier(CascadeYolu());

                if (uyeId == 0 && !ModeliEgit())
                {
                    lblBilgi.Text = "Henüz yüzü kayıtlı üye yok. Üyeler sayfasından 'Yüz Kaydet' ile ekleyin.";
                    return;
                }

                kamera = new VideoCapture(0, VideoCapture.API.DShow);
                if (!kamera.IsOpened)
                {
                    // Bazı bilgisayarlarda DirectShow çalışmaz, varsayılan yöntemle tekrar dene
                    kamera.Dispose();
                    kamera = new VideoCapture(0);
                }
                if (!kamera.IsOpened) { lblBilgi.Text = "Kamera açılamadı. Başka bir program kamerayı kullanıyor olabilir."; return; }

                lblBilgi.Text = uyeId > 0 ? "Kameraya bakın, başınızı hafifçe oynatın..." : "Kameraya bakın...";
                timer1.Start();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        /// <summary>
        /// OpenCV, Türkçe karakter (ü, ı, ş, ğ...) içeren klasör yollarından dosya okuyamaz.
        /// Proje klasörü "SporSalonuTakipYüztanımalı" olduğu için xml dosyası yüklenemiyordu.
        /// Yol Türkçe karakter içeriyorsa dosyayı C:\ProgramData altına kopyalayıp oradan okuruz.
        /// </summary>
        static string CascadeYolu()
        {
            string kaynak = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
            if (!File.Exists(kaynak))
                throw new FileNotFoundException("Yüz bulma dosyası bulunamadı: " + kaynak);

            if (SadeceIngilizce(kaynak)) return kaynak;

            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SporSalonuTakip");
            if (!SadeceIngilizce(klasor)) klasor = @"C:\SporSalonuTakip";
            Directory.CreateDirectory(klasor);
            string hedef = Path.Combine(klasor, "haarcascade_frontalface_default.xml");
            if (!File.Exists(hedef) || new FileInfo(hedef).Length != new FileInfo(kaynak).Length)
                File.Copy(kaynak, hedef, true);
            return hedef;
        }

        static bool SadeceIngilizce(string yol)
        {
            foreach (char c in yol) if (c > 127) return false;
            return true;
        }

        /// <summary>Veritabanındaki yüz fotoğraflarıyla tanıma modelini eğitir. Hiç yüz yoksa false döner.</summary>
        bool ModeliEgit()
        {
            DataTable t = YuzServisi.Hepsi();
            if (t.Rows.Count == 0) return false;

            var resimler = new Image<Gray, byte>[t.Rows.Count];
            var etiketler = new int[t.Rows.Count]; // her fotoğrafın sahibi olan üyenin ID'si
            for (int i = 0; i < t.Rows.Count; i++)
            {
                resimler[i] = new Image<Gray, byte>(100, 100) { Bytes = (byte[])t.Rows[i]["Resim"] };
                etiketler[i] = (int)t.Rows[i]["UyeID"];
            }

            tanima = new LBPHFaceRecognizer();
            // Emgu CV 4.x'te Train, resimleri VectorOfMat, etiketleri VectorOfInt olarak ister
            using (var resimListesi = new VectorOfMat())
            using (var etiketListesi = new VectorOfInt(etiketler))
            {
                foreach (var r in resimler) resimListesi.Push(r.Mat);
                tanima.Train(resimListesi, etiketListesi);
            }
            foreach (var r in resimler) r.Dispose();
            return true;
        }

        /// <summary>Her 200 ms'de kameradan bir kare alır, yüzü bulur, kaydeder veya tanır.</summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                using (Mat kare = new Mat())
                {
                    if (!kamera.Read(kare) || kare.IsEmpty) return;

                    using (Image<Bgr, byte> resim = kare.ToImage<Bgr, byte>())
                    using (Image<Gray, byte> gri = resim.Convert<Gray, byte>())
                    {
                        Rectangle[] yuzler = yuzBulucu.DetectMultiScale(gri, 1.1, 5, new Size(60, 60)); // kameradan biraz uzaktaki yüzler de bulunsun

                        if (yuzler.Length == 0 && uyeId == 0)
                        {
                            lblBilgi.Text = "Yüz bulunamadı, kameraya düz bakın.";
                            lblBilgi.ForeColor = Color.Gray;
                        }
                        else if (yuzler.Length > 1)
                        {
                            lblBilgi.Text = "Kamerada tek kişi olmalı.";
                            lblBilgi.ForeColor = Color.Gray;
                        }
                        else if (yuzler.Length == 1) // sadece tek yüz varken işlem yap
                        {
                            resim.Draw(yuzler[0], new Bgr(Color.LimeGreen), 3);
                            using (Image<Gray, byte> yuz = gri.Copy(yuzler[0]).Resize(100, 100, Inter.Cubic))
                            {
                                yuz._EqualizeHist(); // ışık farkını azaltır
                                if (uyeId > 0) OrnekAl(yuz);
                                else Tani(yuz);
                            }
                        }

                        pbKamera.Image?.Dispose();
                        pbKamera.Image = resim.ToBitmap();
                    }
                }
            }
            catch (Exception ex)
            {
                timer1.Stop();
                Mesaj.Hata(ex);
            }
        }

        void OrnekAl(Image<Gray, byte> yuz)
        {
            ornekler.Add(yuz.Bytes);
            lblBilgi.Text = "Yüz kaydediliyor... " + ornekler.Count + " / " + OrnekSayisi;
            if (ornekler.Count < OrnekSayisi) return;

            timer1.Stop();
            YuzServisi.Kaydet(uyeId, ornekler);
            Mesaj.Bilgi("Yüz kaydedildi.");
            Close();
        }

        void Tani(Image<Gray, byte> yuz)
        {
            FaceRecognizer.PredictionResult sonuc = tanima.Predict(yuz);
            DataRow uye = sonuc.Distance < Esik ? YuzServisi.Uye(sonuc.Label) : null;
            if (uye == null)
            {
                lblBilgi.Text = "Tanınmadı (benzerlik mesafesi: " + sonuc.Distance.ToString("0") + ")";
                lblBilgi.ForeColor = Color.Gray;
                return;
            }

            string durum = uye["Durum"].ToString();
            bool izinVar = durum == "AKTİF" || durum == "YAKINDA BİTECEK";

            lblBilgi.Text = uye["AdSoyad"] + "  •  " + durum + "  •  Bitiş: " + (uye["BitisTarihi"] == DBNull.Value ? "-" : ((DateTime)uye["BitisTarihi"]).ToString("dd.MM.yyyy"))
                          + (izinVar ? "  ✔ Giriş yapıldı" : "  ✖ Giriş izni yok");
            lblBilgi.ForeColor = izinVar ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);

            // Aynı üye 1 dakika içinde tekrar kaydedilmez
            if (izinVar && (sonuc.Label != sonGirisUye || DateTime.Now - sonGirisZamani > TimeSpan.FromMinutes(1)))
            {
                YuzServisi.GirisKaydet(sonuc.Label);
                sonGirisUye = sonuc.Label;
                sonGirisZamani = DateTime.Now;
            }
        }
    }
}
