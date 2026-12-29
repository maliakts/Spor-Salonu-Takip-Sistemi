using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>
    /// Üye ekleme ve düzenleme formu.
    /// uyeId = 0 ise yeni üye, değilse o üyenin bilgileri yüklenir.
    /// </summary>
    public partial class FrmUyeKayit : Form
    {
        readonly int uyeId;
        bool yukleniyor = true; // form doldurulurken olayların çalışmasını engellemek için

        public FrmUyeKayit(int uyeId)
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            Gorunum.DialogBasligi(this, "kisi");
            this.uyeId = uyeId;
        }

        private void FrmUyeKayit_Load(object sender, EventArgs e)
        {
            try
            {
                DataRow uye = null;
                int paketId = 0, antrenorId = 0;

                if (uyeId > 0)
                {
                    uye = UyeServisi.Getir(uyeId);
                    if (uye == null) { Mesaj.Uyari("Üye bulunamadı."); Close(); return; }
                    paketId = Convert.ToInt32(uye["PaketID"]);
                    antrenorId = uye["AntrenorID"] == DBNull.Value ? 0 : Convert.ToInt32(uye["AntrenorID"]);
                }

                // Açılır listeleri doldur
                cmbPaket.DisplayMember = "PaketAdi";
                cmbPaket.ValueMember = "PaketID";
                cmbPaket.DataSource = PaketServisi.Secenekler(paketId);

                cmbAntrenor.DisplayMember = "AdSoyad";
                cmbAntrenor.ValueMember = "AntrenorID";
                cmbAntrenor.DataSource = AntrenorServisi.Secenekler(antrenorId);

                cmbYontem.SelectedIndex = 0;

                if (uye == null)
                {
                    // YENİ ÜYE: varsayılan değerler
                    Text = "Yeni Üye";
                    dtpDogum.Value = DateTime.Today.AddYears(-20);
                    cmbCinsiyet.SelectedIndex = 0;
                    dtpBaslangic.Value = DateTime.Today;
                    chkAktif.Checked = true;
                    numTutar.Value = SeciliPaketUcreti();
                }
                else
                {
                    // DÜZENLEME: üyenin bilgilerini kutulara yaz
                    Text = "Üye Düzenle";
                    txtAd.Text = uye["Ad"].ToString();
                    txtSoyad.Text = uye["Soyad"].ToString();
                    txtTelefon.Text = uye["Telefon"].ToString();
                    txtEmail.Text = uye["Email"].ToString();
                    txtAdres.Text = uye["Adres"].ToString();
                    dtpDogum.Value = Convert.ToDateTime(uye["DogumTarihi"]);
                    cmbCinsiyet.Text = uye["Cinsiyet"].ToString();
                    if (cmbCinsiyet.SelectedIndex == -1) cmbCinsiyet.SelectedIndex = 0;
                    cmbPaket.SelectedValue = paketId;
                    cmbAntrenor.SelectedValue = antrenorId;
                    dtpBaslangic.Value = Convert.ToDateTime(uye["BaslangicTarihi"]);
                    chkAktif.Checked = Convert.ToBoolean(uye["Aktif"]);
                    numTutar.Value = 0; // düzenlemede ödeme zorunlu değil
                }
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }

            yukleniyor = false;
            BitisTarihiniGoster();
        }

        /// <summary>Bitiş tarihi = başlangıç tarihi + paketin ay sayısı.</summary>
        DateTime BitisTarihi()
        {
            var paket = cmbPaket.SelectedItem as DataRowView;
            int ay = paket == null ? 1 : Convert.ToInt32(paket["SureAy"]);
            return dtpBaslangic.Value.Date.AddMonths(ay);
        }

        decimal SeciliPaketUcreti()
        {
            var paket = cmbPaket.SelectedItem as DataRowView;
            return paket == null ? 0 : Convert.ToDecimal(paket["Ucret"]);
        }

        void BitisTarihiniGoster()
        {
            lblBitisTarihi.Text = BitisTarihi().ToString("dd.MM.yyyy");
        }

        private void cmbPaket_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            BitisTarihiniGoster();
            if (uyeId == 0) numTutar.Value = SeciliPaketUcreti(); // yeni üyede ücreti otomatik yaz
        }

        private void dtpBaslangic_ValueChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            BitisTarihiniGoster();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1) Kontroller
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "") { Mesaj.Uyari("Ad ve soyad boş bırakılamaz."); return; }
            if (!Kontrol.TelefonGecerli(txtTelefon.Text)) { Mesaj.Uyari("Telefon numarası 05xx xxx xx xx biçiminde olmalıdır."); return; }
            if (!Kontrol.EpostaGecerli(txtEmail.Text)) { Mesaj.Uyari("E-posta adresi geçerli değil."); return; }
            if (dtpDogum.Value.Date >= DateTime.Today) { Mesaj.Uyari("Doğum tarihi bugünden önce olmalıdır."); return; }
            if (cmbPaket.SelectedValue == null) { Mesaj.Uyari("Lütfen bir paket seçin. (Paket yoksa önce Paketler sayfasından ekleyin.)"); return; }
            if (uyeId == 0 && numTutar.Value <= 0) { Mesaj.Uyari("Yeni üye için ilk ödeme tutarını giriniz."); return; }

            // 2) Formdaki bilgilerden Uye nesnesi oluştur
            int antrenorId = Convert.ToInt32(cmbAntrenor.SelectedValue);
            var uye = new Uye
            {
                UyeID = uyeId,
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = Kontrol.BosIseNull(txtEmail.Text),
                Adres = Kontrol.BosIseNull(txtAdres.Text),
                DogumTarihi = dtpDogum.Value,
                Cinsiyet = cmbCinsiyet.Text,
                PaketID = Convert.ToInt32(cmbPaket.SelectedValue),
                AntrenorID = antrenorId == 0 ? (int?)null : antrenorId,
                BaslangicTarihi = dtpBaslangic.Value,
                BitisTarihi = BitisTarihi(),
                Aktif = chkAktif.Checked
            };

            // 3) Kaydet
            try
            {
                UyeServisi.Kaydet(uye, numTutar.Value, cmbYontem.Text);
                DialogResult = DialogResult.OK; // liste ekranı yenilenir
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
