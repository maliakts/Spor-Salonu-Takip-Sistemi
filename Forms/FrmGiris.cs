using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Giriş ekranı. Varsayılan kullanıcı: admin / 1234</summary>
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
            Simgeler.Yerlestir(lblSolIkon, "antrenor", System.Drawing.Color.White);
            Gorunum.FormuGuzellestir(this);
            Gorunum.Yuvarla(lblSolIkon, 18, true, true);
            ActiveControl = txtSifre; // imleç şifre kutusunda başlasın
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                Mesaj.Uyari("Kullanıcı adı ve şifre giriniz.");
                return;
            }

            try
            {
                if (KullaniciServisi.GirisYap(kullaniciAdi, sifre))
                {
                    DialogResult = DialogResult.OK; 
                    Close();
                }
                else
                {
                    Mesaj.Uyari("Kullanıcı adı veya şifre hatalı.");
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (Exception ex)
            {
                Mesaj.Uyari("Veritabanına bağlanılamadı.\n" +
                            "Bilgisayarda SQL Server (veya Visual Studio ile gelen LocalDB) kurulu olmalıdır.\n" +
                            "Sunucu adınız farklıysa App.config içindeki Data Source değerini düzeltin.\n\n" +
                            ex.Message);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {

        }
    }
}
