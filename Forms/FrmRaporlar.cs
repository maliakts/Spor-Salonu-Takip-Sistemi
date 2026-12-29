using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Raporlar: tarih aralığına göre gelir ve paket bazında üye sayıları.</summary>
    public partial class FrmRaporlar : Form
    {
        // Tabloların üstündeki özet kutuları ve grafikler
        readonly OzetKartlari gelirKartlari = new OzetKartlari("Toplam gelir", "Ödeme sayısı", "Ortalama ödeme", "En yüksek gün");
        readonly SutunGrafik gelirGrafigi = new SutunGrafik("Günlük gelir (TL)");
        readonly SutunGrafik paketGrafigi = new SutunGrafik("Paketlere göre üye sayısı");

        public FrmRaporlar()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvGelir);
            Gorunum.TabloAyarla(dgvPaket);

            GorselleriEkle();

            // Varsayılan aralık: son 30 gün
            dtpBaslangic.Value = DateTime.Today.AddDays(-29);
            dtpBitis.Value = DateTime.Today;

            GelirRaporu();
            PaketRaporu();
        }

        void GorselleriEkle()
        {
            // Sıra: tarih seçimi, kutular, grafik, tablo (Dock: son eklenen değil, en büyük indeks önce yerleşir)
            gelirKartlari.Dock = DockStyle.Top;
            gelirGrafigi.Dock = DockStyle.Top;
            gelirGrafigi.Height = 200;
            tabGelir.Controls.Add(gelirKartlari);
            tabGelir.Controls.Add(gelirGrafigi);
            tabGelir.Controls.SetChildIndex(dgvGelir, 0);
            tabGelir.Controls.SetChildIndex(gelirGrafigi, 1);
            tabGelir.Controls.SetChildIndex(gelirKartlari, 2);

            paketGrafigi.Dock = DockStyle.Top;
            paketGrafigi.Height = 260;
            tabPaket.Controls.Add(paketGrafigi);
            tabPaket.Controls.SetChildIndex(dgvPaket, 0);

            HazirAralik("7 gün", 0, 7);
            HazirAralik("30 gün", 1, 30);
            HazirAralik("3 ay", 2, 90);
        }

        /// <summary>Tek tıkla tarih aralığı seçen küçük buton.</summary>
        void HazirAralik(string yazi, int sira, int gun)
        {
            int en = btnGoster.Width * 7 / 10;   // Göster butonunun sağına dizilir
            var buton = new Button
            {
                Text = yazi, Location = new Point(btnGoster.Right + 16 + sira * (en + 8), btnGoster.Top),
                Size = new Size(en, btnGoster.Height),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(241, 245, 249), ForeColor = Color.FromArgb(30, 41, 59)
            };
            buton.FlatAppearance.BorderSize = 0;
            buton.Click += (s, e) =>
            {
                dtpBitis.Value = DateTime.Today;
                dtpBaslangic.Value = DateTime.Today.AddDays(1 - gun);
                GelirRaporu();
            };
            pnlGelirUst.Controls.Add(buton);
        }

        void GelirRaporu()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                Mesaj.Uyari("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                return;
            }

            try
            {
                DataTable tablo = RaporServisi.GunlukGelir(dtpBaslangic.Value, dtpBitis.Value);
                dgvGelir.DataSource = tablo;

                decimal toplam = 0, enYuksek = 0;
                int adet = 0;
                string enYuksekGun = "-";
                var gunler = new List<KeyValuePair<string, decimal>>();
                foreach (DataRow satir in tablo.Rows)
                {
                    decimal tutar = Convert.ToDecimal(satir["Toplam"]);
                    string gun = Convert.ToDateTime(satir["Tarih"]).ToString("dd.MM");
                    toplam += tutar;
                    adet += Convert.ToInt32(satir["Ödeme Sayısı"]);
                    if (tutar > enYuksek) { enYuksek = tutar; enYuksekGun = gun; }
                    gunler.Add(new KeyValuePair<string, decimal>(gun, tutar));
                }
                gelirKartlari.Goster(toplam.ToString("N0") + " TL", adet.ToString(),
                                     (adet == 0 ? 0 : toplam / adet).ToString("N0") + " TL",
                                     enYuksek == 0 ? "-" : enYuksekGun + "  •  " + enYuksek.ToString("N0") + " TL");
                gelirGrafigi.Goster(gunler, "");
                lblToplamGelir.Text = "Toplam gelir: " + toplam.ToString("N2") + " TL";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        void PaketRaporu()
        {
            try
            {
                DataTable tablo = RaporServisi.PaketRaporu();
                dgvPaket.DataSource = tablo;

                var paketler = new List<KeyValuePair<string, decimal>>();
                foreach (DataRow satir in tablo.Rows)
                    paketler.Add(new KeyValuePair<string, decimal>(satir["Paket"].ToString(), Convert.ToDecimal(satir["Toplam Üye"])));
                paketGrafigi.Goster(paketler, " üye");
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            GelirRaporu();
        }
    }
}
