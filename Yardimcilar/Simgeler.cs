using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>
    /// Programın simgeleri. Emoji yerine kod ile çizilir: her bilgisayarda aynı, net ve tek renk görünür.
    /// Çizimler 24x24 birimlik bir alana göre tanımlıdır ve istenen boyuta büyütülür.
    /// </summary>
    public static class Simgeler
    {
        /// <summary>Kontrolün yazısını kaldırır ve ortasına (veya verilen soldan konuma) simge çizer.</summary>
        public static void Yerlestir(Control kontrol, string ad, Color renk, float oran = 0.55f)
        {
            kontrol.Text = "";
            kontrol.Paint += (s, e) =>
            {
                float boy = kontrol.Height * oran;
                Ciz(e.Graphics, ad, new RectangleF((kontrol.Width - boy) / 2, (kontrol.Height - boy) / 2, boy, boy), renk);
            };
        }

        /// <summary>Menü butonunda yazının soluna simge çizer; renk butonun yazı rengini izler.</summary>
        public static void Menu(Button buton, string ad)
        {
            buton.Paint += (s, e) =>
            {
                float boy = buton.Height * 0.40f;
                Ciz(e.Graphics, ad, new RectangleF(buton.Height * 0.62f, (buton.Height - boy) / 2, boy, boy), buton.ForeColor);
            };
        }

        public static void Ciz(Graphics g, string ad, RectangleF alan, Color renk)
        {
            GraphicsState durum = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(alan.X, alan.Y);
            g.ScaleTransform(alan.Width / 24f, alan.Height / 24f);

            using (var k = new Pen(renk, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                switch (ad)
                {
                    case "ev":
                        Yol(g, k, 3, 11, 12, 3, 21, 11);
                        Yol(g, k, 5, 10, 5, 20, 19, 20, 19, 10);
                        Yol(g, k, 10, 20, 10, 14, 14, 14, 14, 20);
                        break;
                    case "uyeler":
                        g.DrawEllipse(k, 5, 4, 8, 8);
                        g.DrawArc(k, 2, 14, 14, 13, 180, 180);
                        g.DrawArc(k, 12, 4, 8, 8, 280, 160);
                        g.DrawArc(k, 10, 14, 12, 13, 290, 70);
                        break;
                    case "kisi":
                        g.DrawEllipse(k, 8, 3, 8, 8);
                        g.DrawArc(k, 4, 14, 16, 14, 180, 180);
                        break;
                    case "paket":
                        Yol(g, k, 12, 3, 21, 8, 21, 16, 12, 21, 3, 16, 3, 8, 12, 3);
                        Yol(g, k, 3, 8, 12, 13, 21, 8);
                        Yol(g, k, 12, 13, 12, 21);
                        break;
                    case "antrenor":   // halter
                        Yol(g, k, 3, 9, 3, 15);
                        Yol(g, k, 7, 6, 7, 18);
                        Yol(g, k, 7, 12, 17, 12);
                        Yol(g, k, 17, 6, 17, 18);
                        Yol(g, k, 21, 9, 21, 15);
                        break;
                    case "odeme":
                        g.DrawRectangle(k, 3, 5, 18, 14);
                        Yol(g, k, 3, 10, 21, 10);
                        Yol(g, k, 7, 15, 11, 15);
                        break;
                    case "rapor":
                        Yol(g, k, 4, 20, 20, 20);
                        Yol(g, k, 7, 16, 7, 11);
                        Yol(g, k, 12, 16, 12, 5);
                        Yol(g, k, 17, 16, 17, 9);
                        break;
                    case "kamera":
                        Yol(g, k, 3, 8, 7, 8, 9, 5, 15, 5, 17, 8, 21, 8, 21, 19, 3, 19, 3, 8);
                        g.DrawEllipse(k, 8.5f, 9.5f, 7, 7);
                        break;
                    case "cikis":
                        Yol(g, k, 10, 4, 4, 4, 4, 20, 10, 20);
                        Yol(g, k, 9, 12, 20, 12);
                        Yol(g, k, 16, 8, 20, 12, 16, 16);
                        break;
                    case "zil":
                        g.DrawArc(k, 6, 4, 12, 12, 180, 180);
                        Yol(g, k, 6, 10, 6, 15, 4, 17, 20, 17, 18, 15, 18, 10);
                        g.DrawArc(k, 10, 17, 4, 4, 0, 180);
                        break;
                    case "onay":
                        g.DrawEllipse(k, 3, 3, 18, 18);
                        Yol(g, k, 8, 12, 11, 15, 16, 9);
                        break;
                    case "saat":
                        g.DrawEllipse(k, 3, 3, 18, 18);
                        Yol(g, k, 12, 7, 12, 12, 16, 14);
                        break;
                    case "yasak":
                        g.DrawEllipse(k, 3, 3, 18, 18);
                        Yol(g, k, 6, 6, 18, 18);
                        break;
                    case "para":
                        Yol(g, k, 9, 4, 9, 20);
                        g.DrawArc(k, 1, 4, 16, 16, 0, 90);
                        Yol(g, k, 5, 13, 14, 8);
                        Yol(g, k, 5, 17, 14, 12);
                        break;
                }
            g.Restore(durum);
        }

        static void Yol(Graphics g, Pen kalem, params float[] n)
        {
            var noktalar = new PointF[n.Length / 2];
            for (int i = 0; i < noktalar.Length; i++) noktalar[i] = new PointF(n[2 * i], n[2 * i + 1]);
            g.DrawLines(kalem, noktalar);
        }
    }
}
