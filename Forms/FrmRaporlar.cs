using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Raporlar: tarih aralığına göre gelir ve paket bazında üye sayıları.</summary>
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvGelir);
            Gorunum.TabloAyarla(dgvPaket);

            // Varsayılan aralık: bu ayın başından bugüne
            dtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBitis.Value = DateTime.Today;

            GelirRaporu();
            PaketRaporu();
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

                decimal toplam = 0;
                foreach (DataRow satir in tablo.Rows)
                    toplam += Convert.ToDecimal(satir["Toplam"]);
                lblToplamGelir.Text = "Toplam gelir: " + toplam.ToString("N2") + " TL";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        void PaketRaporu()
        {
            try { dgvPaket.DataSource = RaporServisi.PaketRaporu(); }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            GelirRaporu();
        }
    }
}
