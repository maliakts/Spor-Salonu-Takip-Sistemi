using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>
    /// Ana pencere. Solda menü vardır; tıklanan sayfa sağdaki boş alana (pnlIcerik) yerleştirilir.
    /// </summary>
    public partial class FrmAnaMenu : Form
    {
        Button seciliButon; // şu an açık olan menü butonu

        public FrmAnaMenu()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            foreach (Button b in new[] { btnOzet, btnUyeler, btnPaketler, btnAntrenorler, btnOdemeler, btnRaporlar, btnYuz })
                Gorunum.MenuVurgu(b);
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            lblTarih.Text = "👤 admin   |   " + DateTime.Now.ToString("dd MMMM yyyy, dddd");
            SayfaAc(new FrmOzet(), btnOzet);
        }

        /// <summary>Verilen formu sağdaki alanda açar ve menüde ilgili butonu işaretler.</summary>
        void SayfaAc(Form sayfa, Button buton)
        {
            // Önceki sayfayı kapat
            while (pnlIcerik.Controls.Count > 0)
                pnlIcerik.Controls[0].Dispose();

            // Formu panelin içine yerleştir
            sayfa.TopLevel = false;
            sayfa.FormBorderStyle = FormBorderStyle.None;
            sayfa.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(sayfa);
            sayfa.Show();

            lblSayfaBaslik.Text = sayfa.Text;  // sayfanın başlığı (ikonsuz)

            // Seçili menü butonunu mavi yap
            if (seciliButon != null) seciliButon.BackColor = Gorunum.Lacivert;
            seciliButon = buton;
            seciliButon.BackColor = Gorunum.Mavi;
        }

        private void btnOzet_Click(object sender, EventArgs e) { SayfaAc(new FrmOzet(), btnOzet); }
        private void btnUyeler_Click(object sender, EventArgs e) { SayfaAc(new FrmUyeler(), btnUyeler); }
        private void btnPaketler_Click(object sender, EventArgs e) { SayfaAc(new FrmPaketler(), btnPaketler); }
        private void btnAntrenorler_Click(object sender, EventArgs e) { SayfaAc(new FrmAntrenorler(), btnAntrenorler); }
        private void btnOdemeler_Click(object sender, EventArgs e) { SayfaAc(new FrmOdemeler(), btnOdemeler); }
        private void btnRaporlar_Click(object sender, EventArgs e) { SayfaAc(new FrmRaporlar(), btnRaporlar); }
        private void btnYuz_Click(object sender, EventArgs e) { SayfaAc(new FrmYuzTanima(), btnYuz); }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (Mesaj.Onayla("Programdan çıkmak istiyor musunuz?"))
                Close();
        }
    }
}
