using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>
    /// Ana pencere. Solda menü vardır; tıklanan sayfa sağdaki boş alana (pnlIcerik) yerleştirilir.
    /// Üstte sayfa başlığı, tarih/saat, bildirim zili ve kullanıcı bilgisi görünür.
    /// </summary>
    public partial class FrmAnaMenu : Form
    {
        static readonly Font MenuYazi = new Font("Segoe UI", 10.5F);
        static readonly Font MenuKalin = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        static readonly Color MenuYaziRengi = Color.FromArgb(203, 213, 225);

        Button seciliButon; // şu an açık olan menü butonu

        public FrmAnaMenu()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            foreach (Button b in new[] { btnOzet, btnUyeler, btnPaketler, btnAntrenorler, btnOdemeler, btnRaporlar, btnGirisCikis })
                Gorunum.MenuVurgu(b);

            // Simgeler (emoji yerine çizim)
            Simgeler.Menu(btnOzet, "ev");
            Simgeler.Menu(btnUyeler, "uyeler");
            Simgeler.Menu(btnPaketler, "paket");
            Simgeler.Menu(btnAntrenorler, "antrenor");
            Simgeler.Menu(btnOdemeler, "odeme");
            Simgeler.Menu(btnRaporlar, "rapor");
            Simgeler.Menu(btnGirisCikis, "saat");
            Simgeler.Menu(btnCikis, "cikis");
            Simgeler.Yerlestir(lblLogoIkon, "antrenor", System.Drawing.Color.White);
            Simgeler.Yerlestir(btnZil, "zil", System.Drawing.Color.FromArgb(71, 85, 105), 0.45f);

            Gorunum.Yuvarla(lblLogoIkon, 12, true, true);
            Gorunum.DaireYap(lblAvatar);
            Gorunum.DaireYap(lblZilSayi);
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            SaatiYaz();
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

            lblSayfaBaslik.Text = sayfa.Text;                          // sayfanın başlığı (ikonsuz)
            lblYol.Text = "Spor Salonu  /  " + sayfa.Text;

            // Seçili menü butonunu işaretle (koyu zemin, kalın yazı, solda yeşil çizgi)
            if (seciliButon != null)
            {
                seciliButon.BackColor = Gorunum.Lacivert;
                seciliButon.ForeColor = MenuYaziRengi;
                seciliButon.Font = MenuYazi;
            }
            seciliButon = buton;
            seciliButon.BackColor = Gorunum.MenuSecili;
            seciliButon.ForeColor = Color.White;
            seciliButon.Font = MenuKalin;
            pnlMenu.Invalidate(true);

            ZilGuncelle();
        }

        /// <summary>Üstteki tarih ve saat yazısını günceller.</summary>
        void SaatiYaz()
        {
            DateTime simdi = DateTime.Now;
            lblTarih.Text = simdi.ToString("dd MMMM yyyy, dddd") + "\r\n" + simdi.ToString("HH:mm:ss");
        }

        /// <summary>Zil üzerindeki sayı: yakında bitecek + süresi dolmuş üye sayısı.</summary>
        void ZilGuncelle()
        {
            try
            {
                DataRow ozet = RaporServisi.Ozet();
                int sayi = Convert.ToInt32(ozet["YakindaBitecek"]) + Convert.ToInt32(ozet["SuresiDolmus"]);
                lblZilSayi.Text = sayi > 99 ? "99+" : sayi.ToString();
                lblZilSayi.Visible = sayi > 0;
            }
            catch
            {
                lblZilSayi.Visible = false;   // veritabanı yoksa zil sessiz kalır
            }
        }

        private void tmrSaat_Tick(object sender, EventArgs e) { SaatiYaz(); }

        private void btnZil_Click(object sender, EventArgs e) { SayfaAc(new FrmOzet(), btnOzet); }

        private void btnOzet_Click(object sender, EventArgs e) { SayfaAc(new FrmOzet(), btnOzet); }
        private void btnUyeler_Click(object sender, EventArgs e) { SayfaAc(new FrmUyeler(), btnUyeler); }
        private void btnPaketler_Click(object sender, EventArgs e) { SayfaAc(new FrmPaketler(), btnPaketler); }
        private void btnAntrenorler_Click(object sender, EventArgs e) { SayfaAc(new FrmAntrenorler(), btnAntrenorler); }
        private void btnOdemeler_Click(object sender, EventArgs e) { SayfaAc(new FrmOdemeler(), btnOdemeler); }
        private void btnRaporlar_Click(object sender, EventArgs e) { SayfaAc(new FrmRaporlar(), btnRaporlar); }
        private void btnGirisCikis_Click(object sender, EventArgs e) { SayfaAc(new FrmGirisCikis(), btnGirisCikis); }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (Mesaj.Onayla("Programdan çıkmak istiyor musunuz?"))
                Close();
        }
    }
}
