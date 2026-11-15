using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Programın renkleri ve tabloların (DataGridView) ortak görünümü.</summary>
    public static class Gorunum
    {
        public static readonly Color Lacivert = Color.FromArgb(30, 41, 59);   // sol menü
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);      // seçili menü / ana buton
        static readonly Color Mor = Color.FromArgb(79, 70, 229);              // başlık gradyanının ikinci rengi
        static readonly Color SatirUstu = Color.FromArgb(239, 246, 255);      // fare üstüne gelen satır
        static readonly Font KalinYazi = new Font("Segoe UI", 9F, FontStyle.Bold);
        static readonly Font DurumYazisi = new Font("Segoe UI", 8.25F, FontStyle.Bold);

        /// <summary>Tabloya ID gizleme, tarih/para biçimi, durum etiketi ve satır vurgulama olaylarını bağlar.</summary>
        public static void TabloAyarla(DataGridView tablo)
        {
            CiftTampon(tablo);
            tablo.DataBindingComplete += Tablo_DataBindingComplete;
            tablo.CellFormatting += Tablo_CellFormatting;
            tablo.CellPainting += Tablo_CellPainting;
            tablo.CellMouseEnter += Tablo_CellMouseEnter;
            tablo.CellMouseLeave += Tablo_CellMouseLeave;
            tablo.Paint += Tablo_BosYazisi;
        }

        /// <summary>Tabloda hiç kayıt yoksa ortada gri bir bilgi yazısı gösterir.</summary>
        static void Tablo_BosYazisi(object sender, PaintEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (tablo.Rows.Count > 0) return;
            var alan = new Rectangle(0, tablo.ColumnHeadersHeight, tablo.Width, 90);
            TextRenderer.DrawText(e.Graphics, "Kayıt bulunamadı", tablo.Font, alan, Color.FromArgb(148, 163, 184),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr pencere, int mesaj, IntPtr parametre, string metin);

        /// <summary>Boş arama kutusunda silik ipucu yazısı gösterir.</summary>
        static void Ipucu(TextBox kutu, string metin)
        {
            EventHandler uygula = (s, e) => SendMessage(kutu.Handle, 0x1501, (IntPtr)1, metin);
            kutu.HandleCreated += uygula;
            if (kutu.IsHandleCreated) uygula(kutu, EventArgs.Empty);
        }

        /// <summary>Formdaki düz (flat) butonları yuvarlatır ve fare imlecini el yapar.</summary>
        public static void Guzellestir(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var buton = c as Button;
                if (buton != null) ButonuYuvarla(buton);
                Guzellestir(c);
            }
        }

        /// <summary>Paneli soldan sağa mavi-mor gradyanla boyar, içindeki yazıları saydam yapar.</summary>
        public static void BaslikDegrade(Panel panel)
        {
            foreach (Control c in panel.Controls) c.BackColor = Color.Transparent;
            panel.Paint += (s, e) =>
            {
                if (panel.Width <= 0 || panel.Height <= 0) return;
                using (var firca = new LinearGradientBrush(panel.ClientRectangle, Mavi, Mor, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(firca, panel.ClientRectangle);
            };
        }

        static void ButonuYuvarla(Button buton)
        {
            if (buton.FlatStyle != FlatStyle.Flat || buton.Dock != DockStyle.None) return;
            if (buton.FlatAppearance.BorderSize != 0) return;

            buton.Cursor = Cursors.Hand;
            buton.SizeChanged += (s, e) => RegionAyarla(buton);
            RegionAyarla(buton);
        }

        static void RegionAyarla(Button buton)
        {
            if (buton.Width <= 0 || buton.Height <= 0) return;
            using (var yol = YuvarlakYol(new Rectangle(0, 0, buton.Width, buton.Height), 8))
                buton.Region = new Region(yol);
        }

        static GraphicsPath YuvarlakYol(Rectangle kutu, int yaricap)
        {
            int cap = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(kutu.X, kutu.Y, cap, cap, 180, 90);
            yol.AddArc(kutu.Right - cap, kutu.Y, cap, cap, 270, 90);
            yol.AddArc(kutu.Right - cap, kutu.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(kutu.X, kutu.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        /// <summary>Tablonun kaydırırken titremesini azaltır.</summary>
        static void CiftTampon(DataGridView tablo)
        {
            var ozellik = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (ozellik != null) ozellik.SetValue(tablo, true, null);
        }

        /// <summary>Veri yüklenince: ID kolonunu gizle, tarih ve para kolonlarını biçimlendir.</summary>
        static void Tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var tablo = (DataGridView)sender;
            foreach (DataGridViewColumn kolon in tablo.Columns)
            {
                if (kolon.Name == "ID") kolon.Visible = false;               // ID kullanıcıya gösterilmez
                if (kolon.ValueType == typeof(DateTime)) kolon.DefaultCellStyle.Format = "dd.MM.yyyy";
                if (kolon.ValueType == typeof(decimal)) kolon.DefaultCellStyle.Format = "N2";
            }
        }

        static Color DurumRengi(string durum)
        {
            if (durum == "AKTİF") return Color.FromArgb(22, 163, 74);
            if (durum == "YAKINDA BİTECEK") return Color.FromArgb(234, 88, 12);
            if (durum == "SÜRESİ DOLMUŞ") return Color.FromArgb(220, 38, 38);
            if (durum == "PASİF") return Color.FromArgb(100, 116, 139);
            return Color.Empty;
        }

        /// <summary>"Durum" kolonunun yazı rengini ayarlar (etiket çizilemezse bu renk görünür).</summary>
        static void Tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (tablo.Columns[e.ColumnIndex].Name != "Durum") return;

            Color renk = DurumRengi(Convert.ToString(e.Value));
            e.CellStyle.Font = KalinYazi;
            if (renk != Color.Empty) e.CellStyle.ForeColor = renk;
        }

        /// <summary>"Durum" kolonunu yuvarlak köşeli renkli etiket olarak çizer.</summary>
        static void Tablo_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (tablo.Columns[e.ColumnIndex].Name != "Durum") return;

            string durum = Convert.ToString(e.Value);
            Color renk = DurumRengi(durum);
            if (renk == Color.Empty) return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);

            Size yazi = TextRenderer.MeasureText(e.Graphics, durum, DurumYazisi);
            int genislik = Math.Min(yazi.Width + 20, e.CellBounds.Width - 12);
            var kutu = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, genislik, 22);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = YuvarlakYol(kutu, 11))
            using (var zemin = new SolidBrush(Color.FromArgb(34, renk)))
                e.Graphics.FillPath(zemin, yol);

            TextRenderer.DrawText(e.Graphics, durum, DurumYazisi, kutu, renk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        static void Tablo_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.RowIndex < tablo.Rows.Count)
                tablo.Rows[e.RowIndex].DefaultCellStyle.BackColor = SatirUstu;
        }

        static void Tablo_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.RowIndex < tablo.Rows.Count)
                tablo.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
        }

        static readonly Color Odak = Color.FromArgb(239, 246, 255);           // seçili giriş kutusu

        /// <summary>Formdaki butonları, giriş kutularını ve tabloyu tek çağrıda düzenler.</summary>
        public static void FormuGuzellestir(Form form)
        {
            Guzellestir(form);
            GirisKutulari(form);
        }

        /// <summary>İmleç bir kutuya girince kutu açık maviye döner, çıkınca eski rengine geçer.</summary>
        static void GirisKutulari(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var arama = c as TextBox;
                if (arama != null && arama.Name == "txtAra") Ipucu(arama, "Ara...");
                if (c is TextBox || c is NumericUpDown)
                {
                    Color eski = c.BackColor;
                    c.Enter += (s, e) => ((Control)s).BackColor = Odak;
                    c.Leave += (s, e) => ((Control)s).BackColor = eski;
                }
                GirisKutulari(c);
            }
        }

        /// <summary>Özet kartlarını pencere genişliğine eşit paylaştırır ve ince kenarlık çizer.</summary>
        public static void KartlariDuzenle(FlowLayoutPanel kap)
        {
            kap.AutoSize = true;
            kap.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            EventHandler yerlestir = (s, e) =>
            {
                int adet = kap.Controls.Count;
                if (adet == 0) return;
                int genislik = Math.Max(160, (kap.ClientSize.Width - 14 * adet) / adet);
                foreach (Control kart in kap.Controls)
                    if (kart.Width != genislik) kart.Width = genislik;
            };
            kap.SizeChanged += yerlestir;
            yerlestir(kap, EventArgs.Empty);

            foreach (Control kart in kap.Controls)
            {
                Control k = kart;
                k.Paint += (s, e) =>
                {
                    using (var kalem = new Pen(Color.FromArgb(226, 232, 240)))
                        e.Graphics.DrawRectangle(kalem, 0, 0, k.Width - 1, k.Height - 1);
                };
            }
        }

        /// <summary>Seçili menü butonunun soluna ince beyaz bir çizgi çizer.</summary>
        public static void MenuVurgu(Button buton)
        {
            buton.Paint += (s, e) =>
            {
                if (buton.BackColor == Mavi)
                    e.Graphics.FillRectangle(Brushes.White, 0, 0, 4, buton.Height);
            };
        }

        /// <summary>Tabloda seçili satırın ID değerini döndürür. Seçim yoksa 0 döner.</summary>
        public static int SeciliId(DataGridView tablo)
        {
            if (tablo.CurrentRow == null) return 0;
            return Convert.ToInt32(tablo.CurrentRow.Cells["ID"].Value);
        }
    }
}
