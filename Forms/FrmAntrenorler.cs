using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Antrenör listesi.</summary>
    public partial class FrmAntrenorler : Form
    {
        public FrmAntrenorler()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmAntrenorler_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvAntrenorler);
            Listele();
        }

        void Listele()
        {
            try { dgvAntrenorler.DataSource = AntrenorServisi.Liste(); }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using (var form = new FrmAntrenorKayit(0))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvAntrenorler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir antrenör seçin."); return; }

            using (var form = new FrmAntrenorKayit(id))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void dgvAntrenorler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnDuzenle_Click(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvAntrenorler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir antrenör seçin."); return; }
            if (!Mesaj.Onayla("Seçili antrenör silinsin mi?")) return;

            try
            {
                AntrenorServisi.Sil(id); // antrenöre bağlı üye varsa veritabanı izin vermez
                Listele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
