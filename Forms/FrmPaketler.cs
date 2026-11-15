using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Üyelik paketleri listesi.</summary>
    public partial class FrmPaketler : Form
    {
        public FrmPaketler()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmPaketler_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvPaketler);
            Listele();
        }

        void Listele()
        {
            try { dgvPaketler.DataSource = PaketServisi.Liste(); }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using (var form = new FrmPaketKayit(0))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvPaketler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir paket seçin."); return; }

            using (var form = new FrmPaketKayit(id))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void dgvPaketler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnDuzenle_Click(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvPaketler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir paket seçin."); return; }
            if (!Mesaj.Onayla("Seçili paket silinsin mi?")) return;

            try
            {
                PaketServisi.Sil(id); // pakete bağlı üye varsa veritabanı izin vermez
                Listele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
