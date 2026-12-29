using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Antrenör ekleme / düzenleme. antrenorId = 0 ise yeni antrenör.</summary>
    public partial class FrmAntrenorKayit : Form
    {
        readonly int antrenorId;

        public FrmAntrenorKayit(int antrenorId)
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            Gorunum.DialogBasligi(this, "antrenor");
            this.antrenorId = antrenorId;
        }

        private void FrmAntrenorKayit_Load(object sender, EventArgs e)
        {
            if (antrenorId == 0)
            {
                Text = "Yeni Antrenör";
                chkAktif.Checked = true;
                return;
            }

            Text = "Antrenör Düzenle";
            try
            {
                DataRow a = AntrenorServisi.Getir(antrenorId);
                txtAd.Text = a["Ad"].ToString();
                txtSoyad.Text = a["Soyad"].ToString();
                txtTelefon.Text = a["Telefon"].ToString();
                txtEmail.Text = a["Email"].ToString();
                txtUzmanlik.Text = a["Uzmanlik"].ToString();
                txtAciklama.Text = a["Aciklama"].ToString();
                chkAktif.Checked = Convert.ToBoolean(a["Aktif"]);
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "") { Mesaj.Uyari("Ad ve soyad boş bırakılamaz."); return; }
            if (!Kontrol.TelefonGecerli(txtTelefon.Text)) { Mesaj.Uyari("Telefon numarası 05xx xxx xx xx biçiminde olmalıdır."); return; }
            if (!Kontrol.EpostaGecerli(txtEmail.Text)) { Mesaj.Uyari("E-posta adresi geçerli değil."); return; }

            try
            {
                AntrenorServisi.Kaydet(antrenorId, txtAd.Text.Trim(), txtSoyad.Text.Trim(), txtTelefon.Text.Trim(),
                                       Kontrol.BosIseNull(txtEmail.Text), Kontrol.BosIseNull(txtUzmanlik.Text),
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
