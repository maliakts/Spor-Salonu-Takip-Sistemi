using System;
using System.Data;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Üye listesi: arama, durum filtresi, ekle / düzenle / sil.</summary>
    public partial class FrmUyeler : Form
    {
        public FrmUyeler()
        {
            InitializeComponent();
            Gorunum.FormuGuzellestir(this);
        }

        private void FrmUyeler_Load(object sender, EventArgs e)
        {
            Gorunum.TabloAyarla(dgvUyeler);
            cmbDurum.SelectedIndex = 0; // "Tümü" -> bu satır Listele()'yi de çalıştırır
        }

        void Listele()
        {
            try
            {
                DataTable tablo = UyeServisi.Liste(txtAra.Text.Trim(), cmbDurum.Text);
                dgvUyeler.DataSource = tablo;
                lblKayitSayisi.Text = tablo.Rows.Count + " üye listelendi";
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e) { Listele(); }
        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e) { Listele(); }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using (var form = new FrmUyeKayit(0))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvUyeler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir üye seçin."); return; }

            using (var form = new FrmUyeKayit(id))
            {
                if (form.ShowDialog() == DialogResult.OK) Listele();
            }
        }

        // Satıra çift tıklayınca da düzenleme açılır
        private void dgvUyeler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnDuzenle_Click(sender, e);
        }

        /// <summary>Seçili üyenin yüzünü kamera ile kaydeder (yüz ile giriş için).</summary>
        private void btnYuz_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvUyeler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir üye seçin."); return; }

            using (var form = new FrmYuzTanima(id))
                form.ShowDialog();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Gorunum.SeciliId(dgvUyeler);
            if (id == 0) { Mesaj.Uyari("Lütfen listeden bir üye seçin."); return; }

            string adSoyad = dgvUyeler.CurrentRow.Cells["Ad"].Value + " " + dgvUyeler.CurrentRow.Cells["Soyad"].Value;
            if (!Mesaj.Onayla(adSoyad + " silinsin mi?\nÜyenin bütün ödemeleri de silinecek.")) return;

            try
            {
                UyeServisi.Sil(id);
                Listele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }
    }
}
