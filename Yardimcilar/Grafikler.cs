using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Raporlar sayfasının üstündeki özet kutuları. Her kutu: başlık, değer, renk.</summary>
    public class OzetKartlari : Control
    {
        readonly string[] basliklar;
        readonly string[] degerler;
        static readonly Color[] Renkler =
        {
            Color.FromArgb(22, 163, 74), Color.FromArgb(37, 99, 235),
            Color.FromArgb(124, 58, 237), Color.FromArgb(217, 119, 6)
        };

        public OzetKartlari(params string[] basliklar)
        {
            this.basliklar = basliklar;
            degerler = new string[basliklar.Length];
            DoubleBuffered = true;
            ResizeRedraw = true;
            Height = 92;
            BackColor = Color.White;
        }

        public void Goster(params string[] yeniDegerler)
        {
            Array.Copy(yeniDegerler, degerler, Math.Min(yeniDegerler.Length, degerler.Length));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int bosluk = 12;
            int en = (Width - bosluk * (basliklar.Length + 1)) / basliklar.Length;

            using (var baslikYazisi = new Font("Segoe UI", 9F))
            using (var degerYazisi = new Font("Segoe UI", 16F, FontStyle.Bold))
                for (int i = 0; i < basliklar.Length; i++)
                {
                    var kutu = new Rectangle(bosluk + i * (en + bosluk), 6, en, Height - 14);
                    Color renk = Renkler[i % Renkler.Length];
                    using (GraphicsPath yol = Cizim.Yuvarlak(kutu, 10))
                    using (var zemin = new SolidBrush(Color.FromArgb(18, renk)))
                        g.FillPath(zemin, yol);
                    using (var serit = new SolidBrush(renk))
                        g.FillRectangle(serit, kutu.X, kutu.Y + 14, 4, kutu.Height - 28);

                    TextRenderer.DrawText(g, basliklar[i], baslikYazisi, new Rectangle(kutu.X + 14, kutu.Y + 10, kutu.Width - 18, 20),
                        Color.FromArgb(100, 116, 139), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(g, degerler[i] ?? "-", degerYazisi, new Rectangle(kutu.X + 12, kutu.Y + 32, kutu.Width - 16, 36),
                        Color.FromArgb(15, 23, 42), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                }
        }
    }

    /// <summary>Basit sütun grafiği (ek kütüphane gerektirmez).</summary>
    public class SutunGrafik : Control
    {
        readonly string baslik;
        List<KeyValuePair<string, decimal>> veriler = new List<KeyValuePair<string, decimal>>();
        string birim = "";

        public SutunGrafik(string baslik)
        {
            this.baslik = baslik;
            DoubleBuffered = true;
            ResizeRedraw = true;
            Height = 230;
            BackColor = Color.White;
        }

        public void Goster(List<KeyValuePair<string, decimal>> yeniVeriler, string yeniBirim)
        {
            veriler = yeniVeriler;
            birim = yeniBirim;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color gri = Color.FromArgb(100, 116, 139);

            using (var baslikYazisi = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var kucuk = new Font("Segoe UI", 8.25F))
            {
                TextRenderer.DrawText(g, baslik, baslikYazisi, new Point(12, 8), Color.FromArgb(15, 23, 42));

                decimal enBuyuk = 0;
                foreach (var v in veriler) if (v.Value > enBuyuk) enBuyuk = v.Value;
                if (enBuyuk <= 0)
                {
                    TextRenderer.DrawText(g, "Bu aralıkta gösterilecek veri yok", kucuk, ClientRectangle, gri,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    return;
                }

                int ust = 58, alt = Height - 30, sol = 16, sag = Width - 16;
                float dilim = (sag - sol) / (float)veriler.Count;
                int sutun = (int)Math.Max(4, Math.Min(56, dilim * 0.62f));
                int atla = Math.Max(1, (int)Math.Ceiling(48 / dilim));   // dar ekranda etiketler üst üste binmesin

                using (var cizgi = new Pen(Color.FromArgb(226, 232, 240)))
                    g.DrawLine(cizgi, sol, alt, sag, alt);

                for (int i = 0; i < veriler.Count; i++)
                {
                    int orta = (int)(sol + dilim * i + dilim / 2);
                    int boy = (int)Math.Max(3, (alt - ust) * (double)(veriler[i].Value / enBuyuk));
                    var kutu = new Rectangle(orta - sutun / 2, alt - boy, sutun, boy);
                    Color renk = veriler[i].Value == enBuyuk ? Color.FromArgb(21, 128, 61) : Color.FromArgb(74, 201, 126);
                    using (GraphicsPath yol = Cizim.Yuvarlak(kutu, Math.Min(6, Math.Min(sutun, boy) / 2)))
                    using (var dolgu = new SolidBrush(renk))
                        g.FillPath(dolgu, yol);

                    if (i % atla != 0) continue;
                    var alan = new Rectangle(orta - 45, alt + 6, 90, 18);
                    TextRenderer.DrawText(g, veriler[i].Key, kucuk, alan, gri, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
                    if (dilim >= 48)
                        TextRenderer.DrawText(g, veriler[i].Value.ToString("N0") + birim, kucuk,
                            new Rectangle(orta - 45, kutu.Y - 18, 90, 16), Color.FromArgb(30, 41, 59), TextFormatFlags.HorizontalCenter);
                }
            }
        }
    }

    static class Cizim
    {
        /// <summary>Köşeleri yuvarlatılmış dikdörtgen.</summary>
        public static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
        {
            var yol = new GraphicsPath();
            int c = Math.Max(1, yaricap) * 2;
            yol.AddArc(r.X, r.Y, c, c, 180, 90);
            yol.AddArc(r.Right - c, r.Y, c, c, 270, 90);
            yol.AddArc(r.Right - c, r.Bottom - c, c, c, 0, 90);
            yol.AddArc(r.X, r.Bottom - c, c, c, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}
