using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Ödeme listesi: arama, yeni ödeme, silme ve toplam tutar.</summary>
    public partial class FrmOdemeler : Form
    {
        public FrmOdemeler()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmOdemeler_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvOdemeler);
            Listele();
        }

        void Listele()
        {
            try
            {
                DataTable tablo = OdemeServisi.Liste(txtAra.Text.Trim());
                dgvOdemeler.DataSource = tablo;

                // Listelenen ödemelerin toplamı
                decimal toplam = 0;
                foreach (DataRow satir in tablo.Rows)
                    toplam += Convert.ToDecimal(satir["Tutar"]);
                lblToplam.Text = tablo.Rows.Count + " ödeme  |  Toplam: " + toplam.ToString("N2") + " TL";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e) { Listele(); }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using (var form = new FrmOdemeKayit())
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvOdemeler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir ödeme seçin."); return; }
            if (!Mesaj.Onayla("Seçili ödeme silinsin mi?")) return;

            try
            {
                OdemeServisi.Sil(id);
                Listele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
