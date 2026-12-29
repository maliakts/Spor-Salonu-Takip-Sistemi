using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>
    /// Programın renkleri ve ortak görünümü (koyu lacivert menü, açık gri sayfa, yeşil vurgu).
    /// Tasarım "Halı Saha Yönetim Sistemi" ekranlarından örnek alınmıştır.
    /// </summary>
    public static class Gorunum
    {
        public static readonly Color Lacivert = Color.FromArgb(15, 23, 42);       // sol menü zemini
        public static readonly Color MenuSecili = Color.FromArgb(30, 41, 59);     // seçili / üzerine gelinen menü
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);         // ana vurgu rengi
        public static readonly Color KoyuYesil = Color.FromArgb(21, 128, 61);     // üzerine gelinen yeşil buton
        public static readonly Color AcikYesil = Color.FromArgb(240, 253, 244);   // seçili satır / odaklı kutu
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);          // bilgi mesajı
        public static readonly Color Sayfa = Color.FromArgb(243, 244, 246);       // sayfa zemini
        public static readonly Color Cizgi = Color.FromArgb(229, 231, 235);       // ince kenarlıklar
        public static readonly Color Gri = Color.FromArgb(100, 116, 139);         // ikincil yazı
        static readonly Color SatirUstu = Color.FromArgb(248, 250, 252);          // fare üstüne gelen satır
        static readonly Color TabloBaslik = Color.White;                                  // tablo başlık zemini
        static readonly Color Yazi = Color.FromArgb(30, 41, 59);                  // koyu yazı

        static readonly Font KalinYazi = new Font("Segoe UI", 9F, FontStyle.Bold);
        static readonly Font DurumYazisi = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        static readonly Font BaslikYazisi = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        static readonly Font SekmeYazisi = new Font("Segoe UI", 10F);
        static readonly Font SekmeKalin = new Font("Segoe UI", 10F, FontStyle.Bold);
        static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        // ------------------------------------------------------------------ TABLO

        /// <summary>Tabloya ortak görünümü verir; ID gizleme, tarih/para biçimi, durum etiketi ve satır vurgulama olaylarını bağlar.</summary>
        public static void TabloAyarla(DataGridView tablo)
        {
            CiftTampon(tablo);

            tablo.EnableHeadersVisualStyles = false;
            tablo.BackgroundColor = Color.White;
            tablo.BorderStyle = BorderStyle.None;
            tablo.GridColor = Color.FromArgb(232, 236, 241);
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersHeight = 42;
            tablo.RowTemplate.Height = 52;

            DataGridViewCellStyle baslik = tablo.ColumnHeadersDefaultCellStyle;
            baslik.BackColor = TabloBaslik;
            baslik.ForeColor = Color.FromArgb(71, 85, 105);
            baslik.Font = BaslikYazisi;
            baslik.SelectionBackColor = TabloBaslik;
            baslik.SelectionForeColor = Gri;
            baslik.Padding = new Padding(8, 0, 0, 0);
            baslik.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewCellStyle satir = tablo.DefaultCellStyle;
            satir.BackColor = Color.White;
            satir.Font = tablo.Font;
            satir.ForeColor = Yazi;
            satir.SelectionBackColor = Color.FromArgb(236, 253, 243);
            satir.SelectionForeColor = Lacivert;
            satir.Padding = new Padding(8, 0, 0, 0);
            satir.Alignment = DataGridViewContentAlignment.MiddleLeft;

            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            tablo.DataBindingComplete += Tablo_DataBindingComplete;
            tablo.CellFormatting += Tablo_CellFormatting;
            tablo.CellPainting += Tablo_CellPainting;
            tablo.CellMouseEnter += Tablo_CellMouseEnter;
            tablo.CellMouseLeave += Tablo_CellMouseLeave;
            tablo.Paint += Tablo_BosYazisi;
            tablo.Paint += (s, e) =>   // başlığın altındaki ince çizgi
            {
                using (var kalem = new Pen(Color.FromArgb(203, 213, 225)))
                    e.Graphics.DrawLine(kalem, 0, tablo.ColumnHeadersHeight, tablo.Width, tablo.ColumnHeadersHeight);
            };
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

        /// <summary>Tablonun kaydırırken titremesini azaltır.</summary>
        static void CiftTampon(DataGridView tablo)
        {
            var ozellik = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (ozellik != null) ozellik.SetValue(tablo, true, null);
        }

        /// <summary>Veri yüklenince: ID kolonunu gizle, başlıkları büyük harf yap, tarih ve para kolonlarını biçimlendir.</summary>
        static void Tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var tablo = (DataGridView)sender;
            foreach (DataGridViewColumn kolon in tablo.Columns)
            {
                if (kolon.Name == "ID") kolon.Visible = false;               // ID kullanıcıya gösterilmez
                if (kolon.ValueType == typeof(DateTime)) kolon.DefaultCellStyle.Format = "dd.MM.yyyy";
                if (kolon.ValueType == typeof(decimal)) kolon.DefaultCellStyle.Format = "#,##0.00 'TL'";
                if (!string.IsNullOrEmpty(kolon.HeaderText)) kolon.HeaderText = kolon.HeaderText.ToUpper(Turkce);
                KolonDuzeni(kolon);
            }
        }

        /// <summary>Para sağa, adet ortaya hizalanır; uzun yazılı kolonlara daha çok yer verilir.</summary>
        static void KolonDuzeni(DataGridViewColumn kolon)
        {
            if (kolon.ValueType == typeof(decimal))
            {
                kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                kolon.DefaultCellStyle.Padding = new Padding(0, 0, 24, 0);
                kolon.HeaderCell.Style.Padding = new Padding(0, 0, 24, 0);
            }
            else if (kolon.ValueType == typeof(int) && kolon.Name != "ID")
            {
                kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                kolon.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                kolon.DefaultCellStyle.Padding = Padding.Empty;
                kolon.HeaderCell.Style.Padding = Padding.Empty;
            }

            string ad = kolon.Name;
            float agirlik = 100;
            if (ad == "Üye" || ad == "E-posta" || ad == "Uzmanlık" || ad == "Açıklama") agirlik = 150;
            else if (ad == "Ad" || ad == "Telefon" || ad == "Durum") agirlik = 120;
            else if (ad == "Aktif" || ad == "Kalan Gün" || ad == "Süre (Ay)") agirlik = 85;
            kolon.FillWeight = agirlik;
            if (ad == "Durum") kolon.MinimumWidth = 160;   // "YAKINDA BİTECEK" etiketi kesilmesin
        }

        static Color DurumRengi(string durum)
        {
            if (durum == "AKTİF") return Color.FromArgb(22, 163, 74);
            if (durum == "YAKINDA BİTECEK") return Color.FromArgb(234, 88, 12);
            if (durum == "SÜRESİ DOLMUŞ") return Color.FromArgb(220, 38, 38);
            if (durum == "PASİF") return Color.FromArgb(100, 116, 139);
            if (durum == "İÇERİDE") return Color.FromArgb(22, 163, 74);
            if (durum == "ÇIKTI") return Color.FromArgb(100, 116, 139);
            if (durum == "ÇIKIŞ YOK") return Color.FromArgb(234, 88, 12);
            return Color.Empty;
        }

        /// <summary>"Durum" kolonunun yazı rengini ayarlar (etiket çizilemezse bu renk görünür).</summary>
        static void Tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var tablo = (DataGridView)sender;
            string kolonAdi = tablo.Columns[e.ColumnIndex].Name;

            if (kolonAdi == "Telefon")
            {
                string t = Convert.ToString(e.Value);
                long sayi;
                if (t.Length == 11 && long.TryParse(t, out sayi))
                {
                    e.Value = t.Substring(0, 4) + " " + t.Substring(4, 3) + " " + t.Substring(7, 2) + " " + t.Substring(9);
                    e.FormattingApplied = true;
                }
                return;
            }
            if (kolonAdi == "Kalan Gün" && e.Value is int)
            {
                int gun = (int)e.Value;
                e.Value = gun < 0 ? -gun + " gün geçti" : gun + " gün";
                if (gun < 0) e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                else if (gun <= 7) e.CellStyle.ForeColor = Color.FromArgb(234, 88, 12);
                e.FormattingApplied = true;
                return;
            }
            if (kolonAdi != "Durum") return;

            Color renk = DurumRengi(Convert.ToString(e.Value));
            e.CellStyle.Font = KalinYazi;
            if (renk != Color.Empty) e.CellStyle.ForeColor = renk;
        }

        static readonly Color[] SimgeRenkleri =
        {
            Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74), Color.FromArgb(124, 58, 237),
            Color.FromArgb(217, 119, 6), Color.FromArgb(13, 148, 136), Color.FromArgb(219, 39, 119)
        };

        /// <summary>Hücreleri çizer: adın yanında baş harf simgesi, durum etiketleri ve seçili satırın yeşil çizgisi.</summary>
        static void Tablo_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var tablo = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string kolonAdi = tablo.Columns[e.ColumnIndex].Name;
            string deger = Convert.ToString(e.Value);
            DataGridViewColumn ilk = IlkGorunenKolon(tablo);

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            SmoothingMode eskiMod = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color etiket = Color.Empty;
            if (kolonAdi == "Durum") etiket = DurumRengi(deger);
            else if (kolonAdi == "Aktif") etiket = deger == "Evet" ? Yesil : Gri;

            if (etiket != Color.Empty)
                EtiketCiz(e, deger, etiket);
            else if ((kolonAdi == "Üye" || kolonAdi == "Ad") && deger.Length > 0)
                AdCiz(tablo, e, kolonAdi, deger);
            else
                e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground);

            bool secili = tablo.Rows[e.RowIndex].Selected;
            if (secili && ilk != null && ilk.Index == e.ColumnIndex)
                using (var firca = new SolidBrush(Yesil))
                    e.Graphics.FillRectangle(firca, e.CellBounds.X, e.CellBounds.Y, 4, e.CellBounds.Height - 1);

            e.Graphics.SmoothingMode = eskiMod;   // tablonun diğer hücreleri etkilenmesin
            e.Handled = true;
        }

        /// <summary>Ekranda en solda görünen kolon (gizli ID kolonu sayılmaz).</summary>
        static DataGridViewColumn IlkGorunenKolon(DataGridView tablo)
        {
            DataGridViewColumn ilk = null;
            foreach (DataGridViewColumn kolon in tablo.Columns)
                if (kolon.Visible && (ilk == null || kolon.DisplayIndex < ilk.DisplayIndex)) ilk = kolon;
            return ilk;
        }

        static void EtiketCiz(DataGridViewCellPaintingEventArgs e, string metin, Color renk)
        {
            Size yazi = TextRenderer.MeasureText(e.Graphics, metin, DurumYazisi);
            int genislik = Math.Min(yazi.Width + 30, e.CellBounds.Width - 12);
            var kutu = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 26) / 2, genislik, 26);

            using (var yol = YuvarlakYol(kutu, 13))
            using (var zemin = new SolidBrush(Color.FromArgb(28, renk)))
                e.Graphics.FillPath(zemin, yol);
            using (var nokta = new SolidBrush(renk))
                e.Graphics.FillEllipse(nokta, kutu.X + 9, kutu.Y + 10, 6, 6);

            var yaziAlani = new Rectangle(kutu.X + 18, kutu.Y, kutu.Width - 22, kutu.Height);
            TextRenderer.DrawText(e.Graphics, metin, DurumYazisi, yaziAlani, renk,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        static void AdCiz(DataGridView tablo, DataGridViewCellPaintingEventArgs e, string kolonAdi, string ad)
        {
            // Baş harfler: "Üye" kolonunda ad soyad birlikte, "Ad" kolonunda soyad yandaki kolondan alınır
            string tamAd = ad;
            if (kolonAdi == "Ad" && tablo.Columns.Contains("Soyad"))
                tamAd = ad + " " + Convert.ToString(tablo.Rows[e.RowIndex].Cells["Soyad"].Value);

            string[] parcalar = tamAd.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length == 0) return;
            string harfler = parcalar[0].Substring(0, 1);
            if (parcalar.Length > 1) harfler += parcalar[parcalar.Length - 1].Substring(0, 1);
            harfler = harfler.ToUpper(Turkce);

            int toplam = 0;
            foreach (char h in tamAd) toplam += h;
            Color renk = SimgeRenkleri[toplam % SimgeRenkleri.Length];

            var daire = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + (e.CellBounds.Height - 32) / 2, 32, 32);
            using (var zemin = new SolidBrush(Color.FromArgb(32, renk)))
                e.Graphics.FillEllipse(zemin, daire);
            TextRenderer.DrawText(e.Graphics, harfler, DurumYazisi, daire, renk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            var alan = new Rectangle(daire.Right + 10, e.CellBounds.Y, e.CellBounds.Right - daire.Right - 12, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics, ad, KalinYazi, alan, Lacivert,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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

        /// <summary>Tabloda seçili satırın ID değerini döndürür. Seçim yoksa 0 döner.</summary>
        public static int SeciliId(DataGridView tablo)
        {
            if (tablo.CurrentRow == null) return 0;
            return Convert.ToInt32(tablo.CurrentRow.Cells["ID"].Value);
        }

        // ------------------------------------------------------------------ FORM

        /// <summary>Formdaki butonları, giriş kutularını, sayfa kartını ve sekmeleri tek çağrıda düzenler.</summary>
        public static void FormuGuzellestir(Form form)
        {
            Guzellestir(form);
            GrupKutulari(form);   // kutu cercevelerinden once: zemini temizler
            GirisKutulari(form);
            SayfaKarti(form);
            SekmeleriBul(form);
            YumusakKutular(form);
            SolPanelDegrade(form);
            BilgiSeridi(form);
        }

        /// <summary>Eski tip grup çerçevelerini ince, yuvarlak köşeli bölümlere çevirir.</summary>
        static void GrupKutulari(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var grup = c as GroupBox;
                if (grup != null) grup.Paint += GrupCiz;
                GrupKutulari(c);
            }
        }

        static void GrupCiz(object sender, PaintEventArgs e)
        {
            var grup = (GroupBox)sender;
            e.Graphics.Clear(grup.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Size yazi = TextRenderer.MeasureText(grup.Text, SekmeKalin);
            int ust = yazi.Height / 2;
            using (var yol = YuvarlakYol(new Rectangle(0, ust, grup.Width - 1, grup.Height - ust - 1), 10))
            using (var kalem = new Pen(Color.FromArgb(203, 213, 225)))
                e.Graphics.DrawPath(kalem, yol);
            using (var zemin = new SolidBrush(grup.BackColor))
                e.Graphics.FillRectangle(zemin, 10, 0, yazi.Width + 6, yazi.Height);
            TextRenderer.DrawText(e.Graphics, grup.Text, SekmeKalin, new Point(13, 0), KoyuYesil);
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

        static void ButonuYuvarla(Button buton)
        {
            if (buton.FlatStyle != FlatStyle.Flat || buton.Dock != DockStyle.None) return;
            if (buton.FlatAppearance.BorderSize != 0) return;
            if (buton.Parent != null && buton.Parent.Name == "pnlMenu") return;   // menü butonları MenuVurgu'da

            buton.Cursor = Cursors.Hand;
            if (buton.FlatAppearance.MouseOverBackColor.IsEmpty)
            {
                buton.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(buton.BackColor, 0.02F);
                buton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(buton.BackColor, 0.08F);
            }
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
            return KoseYolu(kutu, yaricap, true, true);
        }

        /// <summary>Üst ve/veya alt köşeleri yuvarlak bir yol üretir.</summary>
        static GraphicsPath KoseYolu(Rectangle kutu, int yaricap, bool ust, bool alt)
        {
            int cap = yaricap * 2;
            var yol = new GraphicsPath();
            if (ust) yol.AddArc(kutu.X, kutu.Y, cap, cap, 180, 90);
            else yol.AddLine(kutu.X, kutu.Y, kutu.X, kutu.Y);

            if (ust) yol.AddArc(kutu.Right - cap, kutu.Y, cap, cap, 270, 90);
            else yol.AddLine(kutu.Right, kutu.Y, kutu.Right, kutu.Y);

            if (alt) yol.AddArc(kutu.Right - cap, kutu.Bottom - cap, cap, cap, 0, 90);
            else yol.AddLine(kutu.Right, kutu.Bottom, kutu.Right, kutu.Bottom);

            if (alt) yol.AddArc(kutu.X, kutu.Bottom - cap, cap, cap, 90, 90);
            else yol.AddLine(kutu.X, kutu.Bottom, kutu.X, kutu.Bottom);

            yol.CloseFigure();
            return yol;
        }

        /// <summary>Kontrolün köşelerini yuvarlar (boyut değişince de güncellenir).</summary>
        public static void Yuvarla(Control kontrol, int yaricap, bool ust, bool alt)
        {
            kontrol.SizeChanged += (s, e) => BolgeAyarla(kontrol, yaricap, ust, alt);
            BolgeAyarla(kontrol, yaricap, ust, alt);
        }

        static void BolgeAyarla(Control kontrol, int yaricap, bool ust, bool alt)
        {
            if (kontrol.Width <= 0 || kontrol.Height <= 0) return;
            using (var yol = KoseYolu(new Rectangle(0, 0, kontrol.Width, kontrol.Height), yaricap, ust, alt))
                kontrol.Region = new Region(yol);
        }

        /// <summary>Kontrolü daire yapar (avatar, bildirim rozeti gibi).</summary>
        public static void DaireYap(Control kontrol)
        {
            EventHandler ayarla = (s, e) =>
            {
                if (kontrol.Width <= 0 || kontrol.Height <= 0) return;
                using (var yol = new GraphicsPath())
                {
                    yol.AddEllipse(0, 0, kontrol.Width, kontrol.Height);
                    kontrol.Region = new Region(yol);
                }
            };
            kontrol.SizeChanged += ayarla;
            ayarla(kontrol, EventArgs.Empty);
        }

        /// <summary>Üstte araç çubuğu, ortada tablo, altta bilgi satırı olan sayfaları tek bir yuvarlak köşeli kart gibi gösterir.</summary>
        static void SayfaKarti(Form form)
        {
            DataGridView tablo = null;
            PictureBox resim = null;
            Panel ust = null, alt = null;

            foreach (Control c in form.Controls)
            {
                if (c is DataGridView && c.Dock == DockStyle.Fill) tablo = (DataGridView)c;
                else if (c is PictureBox && c.Dock == DockStyle.Fill) resim = (PictureBox)c;
                else if (c is Panel && c.Dock == DockStyle.Top && ust == null) ust = (Panel)c;
                else if (c is Panel && c.Dock == DockStyle.Bottom && alt == null) alt = (Panel)c;
            }

            Control orta = tablo != null ? (Control)tablo : resim;
            if (orta == null) return;

            if (ust != null)
            {
                Yuvarla(ust, 12, true, false);
                ButonlariSagaYasla(ust);
            }
            if (alt != null) Yuvarla(alt, 12, false, true);
            if (ust == null || alt == null) Yuvarla(orta, 12, ust == null, alt == null);
        }

        /// <summary>
        /// Araç çubuğundaki butonları sağ kenara dizer (Halı Saha tasarımındaki gibi).
        /// Pencere darsa soldaki kutularla üst üste binmesin diye soldan sağa dizilmeye devam eder.
        /// </summary>
        static void ButonlariSagaYasla(Panel ust)
        {
            var butonlar = new List<Button>();
            foreach (Control c in ust.Controls)
                if (c is Button) butonlar.Add((Button)c);
            if (butonlar.Count == 0) return;
            butonlar.Sort((a, b) => a.Left.CompareTo(b.Left));

            EventHandler yerlestir = (s, e) =>
            {
                int solSinir = 0;                       // butonlar dışındaki kontrollerin en sağ kenarı
                foreach (Control c in ust.Controls)
                    if (!(c is Button)) solSinir = Math.Max(solSinir, c.Right);

                int toplam = 10 * (butonlar.Count - 1);
                foreach (Button b in butonlar) toplam += b.Width;

                int x = Math.Max(solSinir + 16, ust.ClientSize.Width - 20 - toplam);
                foreach (Button b in butonlar)
                {
                    b.Left = x;
                    x += b.Width + 10;
                }
            };
            ust.SizeChanged += yerlestir;
            yerlestir(ust, EventArgs.Empty);
        }

        // ------------------------------------------------------------------ GİRİŞ KUTULARI

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr pencere, int mesaj, IntPtr parametre, string metin);

        /// <summary>Boş arama kutusunda silik ipucu yazısı gösterir.</summary>
        static void Ipucu(TextBox kutu, string metin)
        {
            EventHandler uygula = (s, e) => SendMessage(kutu.Handle, 0x1501, (IntPtr)1, metin);
            kutu.HandleCreated += uygula;
            if (kutu.IsHandleCreated) uygula(kutu, EventArgs.Empty);
        }

        /// <summary>İmleç bir kutuya girince kutu açık yeşile döner, çıkınca eski rengine geçer.</summary>
        static void GirisKutulari(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var arama = c as TextBox;
                if (arama != null && arama.Name == "txtAra") Ipucu(arama, "Ara...");
                if (c is TextBox || c is NumericUpDown)
                {
                    Color eski = c.BackColor;
                    c.Enter += (s, e) => ((Control)s).BackColor = AcikYesil;
                    c.Leave += (s, e) => ((Control)s).BackColor = eski;
                }
                GirisKutulari(c);
            }
        }

        // ------------------------------------------------------------------ ÖZET KARTLARI

        /// <summary>Özet kartlarını pencere genişliğine eşit paylaştırır, köşelerini yuvarlar ve ince kenarlık çizer.</summary>
        public static void KartlariDuzenle(FlowLayoutPanel kap)
        {
            kap.AutoSize = true;
            kap.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            EventHandler yerlestir = (s, e) =>
            {
                int adet = kap.Controls.Count;
                if (adet == 0) return;
                int genislik = Math.Max(150, (kap.ClientSize.Width - 14 * adet) / adet);
                foreach (Control kart in kap.Controls)
                    if (kart.Width != genislik) kart.Width = genislik;
            };
            kap.SizeChanged += yerlestir;
            yerlestir(kap, EventArgs.Empty);

            foreach (Control kart in kap.Controls)
            {
                Control k = kart;
                Yuvarla(k, 12, true, true);
                k.Paint += (s, e) =>
                {
                    using (var firca = new SolidBrush(KartRengi(k)))
                        e.Graphics.FillRectangle(firca, 0, 0, k.Width, 4);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var yol = YuvarlakYol(new Rectangle(0, 0, k.Width - 1, k.Height - 1), 12))
                    using (var kalem = new Pen(Cizgi))
                        e.Graphics.DrawPath(kalem, yol);
                };

                // Kart içindeki "...Ikon" etiketlerini yuvarlak kare yap
                foreach (Control ic in k.Controls)
                    if (ic.Name.EndsWith("Ikon")) Yuvarla(ic, 12, true, true);

                // Büyük sayı karta sığmazsa (ör. yüksek gelir tutarı) yazı biraz küçülür
                foreach (Control ic in k.Controls)
                    if (ic is Label && ic.Font.Size >= 15F && !ic.Name.EndsWith("Ikon"))
                        SigdirYazi((Label)ic, k);
            }
        }

        static void SigdirYazi(Label yazi, Control kart)
        {
            Font asil = yazi.Font;
            EventHandler sigdir = (s, e) =>
            {
                float boyut = asil.Size;
                int yer = kart.Width - yazi.Left - 8;
                while (boyut > 11F)
                {
                    using (var deneme = new Font(asil.FontFamily, boyut, asil.Style))
                        if (TextRenderer.MeasureText(yazi.Text, deneme).Width <= yer) break;
                    boyut -= 0.5F;
                }
                if (Math.Abs(yazi.Font.Size - boyut) > 0.1F)
                    yazi.Font = new Font(asil.FontFamily, boyut, asil.Style);
            };
            yazi.TextChanged += sigdir;
            kart.SizeChanged += sigdir;
        }

        /// <summary>Kartın üst şeridinin rengi, simge etiketinin adına göre seçilir.</summary>
        static Color KartRengi(Control kart)
        {
            foreach (Control c in kart.Controls)
            {
                if (c.Name == "lblToplamIkon") return Mavi;
                if (c.Name == "lblAktifIkon") return Yesil;
                if (c.Name == "lblYakindaIkon") return Color.FromArgb(245, 158, 11);
                if (c.Name == "lblDolmusIkon") return Color.FromArgb(220, 38, 38);
                if (c.Name == "lblGelirIkon") return Color.FromArgb(124, 58, 237);
            }
            return Gri;
        }

        // ------------------------------------------------------------------ YUMUŞAK GİRİŞ KUTULARI

        static readonly Color KutuKenari = Color.FromArgb(203, 213, 225);

        /// <summary>
        /// Metin kutularının sert siyah çerçevesi yerine yuvarlak, açık renkli bir çerçeve çizer.
        /// Kutunun konumu aynı kalır; çerçeve kutunun durduğu panele boyanır.
        /// </summary>
        static void YumusakKutular(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var kutu = c as TextBox;
                if (kutu != null) KutuCercevesi(kutu);
                else YumusakKutular(c);
            }
        }

        static void KutuCercevesi(TextBox kutu)
        {
            Control zemin = kutu.Parent;
            if (zemin == null || kutu.BorderStyle == BorderStyle.None) return;

            Rectangle yer = kutu.Bounds;                 // tasarımdaki yeri
            kutu.BorderStyle = BorderStyle.None;

            // Çerçeve eski kutunun yerini kaplar, yazı alanı bunun içinde ortalanır
            int ic = 8;
            if (kutu.Multiline)
                kutu.SetBounds(yer.X + ic, yer.Y + 4, yer.Width - 2 * ic, yer.Height - 8);
            else
                kutu.SetBounds(yer.X + ic, yer.Y + Math.Max(0, (yer.Height - kutu.PreferredHeight) / 2), yer.Width - 2 * ic, kutu.PreferredHeight);

            int ustPay = kutu.Top - yer.Top, altPay = yer.Bottom - kutu.Bottom;

            zemin.Paint += (s, e) =>
            {
                if (!kutu.Visible) return;
                var alan = new Rectangle(kutu.Left - ic, kutu.Top - ustPay, kutu.Width + 2 * ic - 1, kutu.Height + ustPay + altPay - 1);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var yol = YuvarlakYol(alan, 7))
                using (var firca = new SolidBrush(kutu.BackColor))
                using (var kalem = new Pen(kutu.Focused ? Yesil : KutuKenari))
                {
                    e.Graphics.FillPath(firca, yol);
                    e.Graphics.DrawPath(kalem, yol);
                }
            };

            EventHandler yenile = (s, e) => zemin.Invalidate();
            kutu.Enter += yenile;
            kutu.Leave += yenile;
            kutu.BackColorChanged += yenile;
            kutu.LocationChanged += yenile;

            // Çerçevenin boş kısmına tıklanınca da imleç kutuya girsin
            zemin.MouseClick += (s, e) =>
            {
                if (new Rectangle(kutu.Left - ic, kutu.Top - ustPay, kutu.Width + 2 * ic, kutu.Height + ustPay + altPay).Contains(e.Location))
                    kutu.Focus();
            };
        }

        /// <summary>Giriş ekranının sol panelini yukarıdan aşağıya geçişli boyar.</summary>
        static void SolPanelDegrade(Form form)
        {
            foreach (Control c in form.Controls)
            {
                var panel = c as Panel;
                if (panel == null || panel.Name != "pnlSol") continue;

                foreach (Control ic in panel.Controls)
                    if (ic.BackColor == panel.BackColor || ic is Label && !ic.Name.EndsWith("Ikon"))
                        ic.BackColor = Color.Transparent;

                panel.Paint += (s, e) =>
                {
                    if (panel.Width <= 0 || panel.Height <= 0) return;
                    using (var firca = new LinearGradientBrush(panel.ClientRectangle, Lacivert,
                        Color.FromArgb(20, 83, 45), LinearGradientMode.ForwardDiagonal))
                        e.Graphics.FillRectangle(firca, panel.ClientRectangle);
                };
            }
        }

        // ------------------------------------------------------------------ MENÜ

        /// <summary>Seçili menü butonunun soluna yeşil bir çizgi çizer.</summary>
        public static void MenuVurgu(Button buton)
        {
            // Butonu kenarlardan içeri alıp köşelerini yuvarlar (seçim "hap" gibi görünür)
            using (var yol = YuvarlakYol(new Rectangle(10, 0, buton.Width - 20, buton.Height), 10))
                buton.Region = new Region(yol);

            buton.Paint += (s, e) =>
            {
                if (buton.BackColor != MenuSecili) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var yol = YuvarlakYol(new Rectangle(14, 12, 4, buton.Height - 24), 2))
                using (var firca = new SolidBrush(Yesil))
                    e.Graphics.FillPath(firca, yol);
            };
        }

        /// <summary>Paneli soldan sağa yeşil gradyanla boyar, içindeki yazıları saydam yapar.</summary>
        public static void BaslikDegrade(Panel panel)
        {
            foreach (Control c in panel.Controls) c.BackColor = Color.Transparent;
            panel.Paint += (s, e) =>
            {
                if (panel.Width <= 0 || panel.Height <= 0) return;
                using (var firca = new LinearGradientBrush(panel.ClientRectangle, Yesil, KoyuYesil, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(firca, panel.ClientRectangle);
            };
        }

        // ------------------------------------------------------------------ SEKMELER

        static void SekmeleriBul(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                var sekme = c as TabControl;
                if (sekme != null) SekmeAyarla(sekme);
                SekmeleriBul(c);
            }
        }

        /// <summary>Sekme başlıklarını düz çizer; seçili sekmenin altında yeşil çizgi olur.</summary>
        static void SekmeAyarla(TabControl sekme)
        {
            sekme.DrawMode = TabDrawMode.OwnerDrawFixed;
            sekme.SizeMode = TabSizeMode.Fixed;
            sekme.ItemSize = new Size(160, 38);
            sekme.Padding = new Point(18, 6);
            SekmeCercevesiniGizle(sekme);
            sekme.DrawItem += (s, e) =>
            {
                var tab = (TabControl)s;
                bool secili = e.Index == tab.SelectedIndex;
                Rectangle alan = e.Bounds;

                using (var zemin = new SolidBrush(secili ? Color.White : Sayfa))
                    e.Graphics.FillRectangle(zemin, alan);

                TextRenderer.DrawText(e.Graphics, tab.TabPages[e.Index].Text, secili ? SekmeKalin : SekmeYazisi, alan,
                    secili ? Yesil : Gri, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                if (secili)
                    using (var cizgi = new SolidBrush(Yesil))
                        e.Graphics.FillRectangle(cizgi, alan.X, alan.Bottom - 3, alan.Width, 3);
            };
        }

        /// <summary>Windows'un sekmelerde çizdiği kabartmalı çerçeveyi keser; sadece başlıklar ve sayfa görünür.</summary>
        static void SekmeCercevesiniGizle(TabControl sekme)
        {
            EventHandler kes = (s, e) =>
            {
                if (!sekme.IsHandleCreated || sekme.TabCount == 0) return;
                var alan = new Region(sekme.DisplayRectangle);
                for (int i = 0; i < sekme.TabCount; i++)
                {
                    Rectangle r = sekme.GetTabRect(i);
                    alan.Union(new Rectangle(r.X + 2, r.Y + 1, r.Width - 4, r.Height - 1));
                }
                sekme.Region = alan;
            };
            sekme.HandleCreated += kes;
            sekme.SizeChanged += kes;
            sekme.SelectedIndexChanged += kes;
        }

        // ------------------------------------------------------------------ GİRİŞ - ÇIKIŞ EKRANI

        /// <summary>Giriş - çıkış ekranının bilgi alanını yazı rengine göre boyar (yeşil: giriş yapıldı, kırmızı: izin yok).</summary>
        static void BilgiSeridi(Form form)
        {
            Control[] bulunan = form.Controls.Find("lblBilgi", true);
            if (form.Name != "FrmGirisCikis" || bulunan.Length == 0) return;

            Control yazi = bulunan[0];
            yazi.ForeColorChanged += (s, e) =>
            {
                Color zemin = Color.White;
                if (yazi.ForeColor.ToArgb() == Color.FromArgb(22, 163, 74).ToArgb()) zemin = Color.FromArgb(220, 252, 231);
                if (yazi.ForeColor.ToArgb() == Color.FromArgb(220, 38, 38).ToArgb()) zemin = Color.FromArgb(254, 226, 226);
                yazi.Parent.BackColor = zemin;
                yazi.BackColor = zemin;
            };
        }

        // ------------------------------------------------------------------ DİYALOG BAŞLIĞI

        /// <summary>
        /// Kayıt/düzenleme pencerelerinin üstüne simgeli bir başlık şeridi ekler.
        /// Mevcut kontroller aşağı kaydırılır, pencere şerit kadar uzar; başlık, formun Text değerini izler.
        /// </summary>
        public static void DialogBasligi(Form form, string simge)
        {
            const int yukseklik = 68;

            foreach (Control c in form.Controls) c.Top += yukseklik;
            form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + yukseklik);

            var serit = new Panel { Dock = DockStyle.Top, Height = yukseklik, BackColor = Color.White };
            serit.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Cizgi))
                    e.Graphics.DrawLine(kalem, 0, serit.Height - 1, serit.Width, serit.Height - 1);
            };

            var ikon = new Label
            {
                BackColor = Color.FromArgb(220, 252, 231),
                Size = new Size(44, 44), Location = new Point(22, 12)
            };
            Simgeler.Yerlestir(ikon, simge, KoyuYesil);
            Yuvarla(ikon, 12, true, true);

            var baslik = new Label
            {
                Text = form.Text, AutoSize = true, Location = new Point(78, 13),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Lacivert
            };
            var alt = new Label
            {
                Text = "Bilgileri doldurup Kaydet'e basın", AutoSize = true, Location = new Point(80, 40),
                Font = new Font("Segoe UI", 8.5F), ForeColor = Gri
            };
            form.TextChanged += (s, e) => baslik.Text = form.Text;

            serit.Controls.Add(ikon);
            serit.Controls.Add(baslik);
            serit.Controls.Add(alt);
            form.Controls.Add(serit);
        }
    }
}
