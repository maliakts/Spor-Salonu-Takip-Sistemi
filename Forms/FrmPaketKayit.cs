using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Paket ekleme / düzenleme. paketId = 0 ise yeni paket.</summary>
    public partial class FrmPaketKayit : Form
    {
        readonly int paketId;

        public FrmPaketKayit(int paketId)
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            Gorunum.DialogBasligi(this, "paket");
            this.paketId = paketId;
        }

        private void FrmPaketKayit_Load(object sender, EventArgs e)
        {
            if (paketId == 0)
            {
                Text = "Yeni Paket";
                numSure.Value = 1;
                chkAktif.Checked = true;
                return;
            }

            Text = "Paket Düzenle";
            try
            {
                DataRow paket = PaketServisi.Getir(paketId);
                txtAd.Text = paket["PaketAdi"].ToString();
                numSure.Value = Convert.ToInt32(paket["SureAy"]);
                numUcret.Value = Convert.ToDecimal(paket["Ucret"]);
                txtAciklama.Text = paket["Aciklama"].ToString();
                chkAktif.Checked = Convert.ToBoolean(paket["Aktif"]);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "") { Mesaj.Uyari("Paket adı boş bırakılamaz."); return; }
            if (Math.Round(numUcret.Value, 2) <= 0) { Mesaj.Uyari("Ücret 0'dan büyük olmalıdır."); return; }

            try
            {
                PaketServisi.Kaydet(paketId, txtAd.Text.Trim(), (int)numSure.Value, numUcret.Value,
                                    Kontrol.BosIseNull(txtAciklama.Text), chkAktif.Checked);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
