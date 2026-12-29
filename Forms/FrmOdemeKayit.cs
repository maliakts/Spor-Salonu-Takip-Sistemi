using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Yeni ödeme ekleme formu.</summary>
    public partial class FrmOdemeKayit : Form
    {
        public FrmOdemeKayit()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            Gorunum.DialogBasligi(this, "odeme");
        }

        private void FrmOdemeKayit_Load(object sender, EventArgs e)
        {
            try
            {
                cmbUye.DisplayMember = "Gosterim";
                cmbUye.ValueMember = "UyeID";
                cmbUye.DataSource = UyeServisi.Secenekler();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }

            dtpTarih.Value = DateTime.Today;
            cmbYontem.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null) { Mesaj.Uyari("Lütfen bir üye seçin."); return; }
            if (Math.Round(numTutar.Value, 2) <= 0) { Mesaj.Uyari("Tutar 0'dan büyük olmalıdır."); return; }

            try
            {
                // Tarih olarak seçilen gün + şu anki saat kaydedilir
                DateTime tarih = dtpTarih.Value.Date + DateTime.Now.TimeOfDay;
                OdemeServisi.Ekle(Convert.ToInt32(cmbUye.SelectedValue), tarih, numTutar.Value,
                                  cmbYontem.Text, Kontrol.BosIseNull(txtAciklama.Text));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
