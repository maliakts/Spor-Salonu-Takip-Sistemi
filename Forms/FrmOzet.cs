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

                dgvTakip.DataSource = RaporServisi.TakipEdilecekUyeler();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
