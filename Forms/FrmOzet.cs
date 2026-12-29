using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Genel özet: sayı kutucukları ve takip edilmesi gereken üyeler.</summary>
    public partial class FrmOzet : Form
    {
        public FrmOzet()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
            Gorunum.KartlariDuzenle(flpKartlar);
            Gorunum.Yuvarla(pnlTablo, 12, true, true);
            Simgeler.Yerlestir(lblToplamIkon, "uyeler", System.Drawing.Color.FromArgb(37, 99, 235));
            Simgeler.Yerlestir(lblAktifIkon, "onay", System.Drawing.Color.FromArgb(22, 163, 74));
            Simgeler.Yerlestir(lblYakindaIkon, "saat", System.Drawing.Color.FromArgb(217, 119, 6));
            Simgeler.Yerlestir(lblDolmusIkon, "yasak", System.Drawing.Color.FromArgb(220, 38, 38));
            Simgeler.Yerlestir(lblGelirIkon, "para", System.Drawing.Color.FromArgb(124, 58, 237));
            Simgeler.Yerlestir(lblAntrenorIkon, "antrenor", System.Drawing.Color.FromArgb(71, 85, 105));
        }

        private void FrmOzet_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvTakip);
            try
            {
                DataRow ozet = RaporServisi.Ozet();

                // Kartlar Designer'da hazır, burada sadece sayıları yazıyoruz
                lblToplam.Text = ozet["ToplamUye"].ToString();
                lblAktif.Text = ozet["AktifUye"].ToString();
                lblYakinda.Text = ozet["YakindaBitecek"].ToString();
                lblDolmus.Text = ozet["SuresiDolmus"].ToString();
                lblGelir.Text = Convert.ToDecimal(ozet["BuAyGelir"]).ToString("N2") + " TL";
                lblAntrenor.Text = ozet["Antrenor"].ToString();

                DataTable takip = RaporServisi.TakipEdilecekUyeler();
                dgvTakip.DataSource = takip;
                lblKayit.Text = takip.Rows.Count + " kayıt";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
