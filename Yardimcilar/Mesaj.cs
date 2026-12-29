using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Kullanıcıya gösterilen mesaj kutuları tek yerde toplanır.</summary>
    public static class Mesaj
    {
        public static void Bilgi(string metin)
        {
            MesajKutusu.Goster("Bilgi", metin, Gorunum.Mavi, "i", false);
        }

        public static void Uyari(string metin)
        {
            MesajKutusu.Goster("Uyarı", metin, Color.FromArgb(234, 88, 12), "!", false);
        }

        /// <summary>"Emin misiniz?" sorusu. Evet'e basılırsa true döner.</summary>
        public static bool Onayla(string soru)
        {
            return MesajKutusu.Goster("Onay", soru, Gorunum.Yesil, "?", true) == DialogResult.Yes;
        }

        /// <summary>Hata mesajını anlaşılır şekilde gösterir.</summary>
        public static void Hata(Exception ex)
        {
            string metin = ex.Message;

            var sqlHata = ex as SqlException;
            if (sqlHata != null)
            {
                if (sqlHata.Number == 547 && sqlHata.Message.Contains("DELETE"))   // silinmek istenen kayıt kullanılıyor
                    metin = "Bu kayıt başka kayıtlarda kullanıldığı için silinemez.\n(Örneğin pakete veya antrenöre bağlı üyeler var.)";
                else if (sqlHata.Number == 2627 || sqlHata.Number == 2601) // benzersiz alan tekrarı
                    metin = "Bu isimde bir kayıt zaten var.";
                else
                    metin = "Veritabanı hatası:\n" + sqlHata.Message;
            }

            MesajKutusu.Goster("Hata", metin, Color.FromArgb(220, 38, 38), "✕", false);
        }
    }

    /// <summary>Windows'un standart mesaj kutusu yerine kullanılan düz ve renkli mesaj penceresi.</summary>
    class MesajKutusu : Form
    {
        public static DialogResult Goster(string baslik, string metin, Color renk, string simge, bool soru)
        {
            using (var kutu = new MesajKutusu(baslik, metin, renk, simge, soru))
            {
                Form sahip = Form.ActiveForm;
                return sahip != null ? kutu.ShowDialog(sahip) : kutu.ShowDialog();
            }
        }

        MesajKutusu(string baslik, string metin, Color renk, string simge, bool soru)
        {
            const int genislik = 440;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            var serit = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = renk };

            var daire = new Label
            {
                Text = simge, ForeColor = Color.White, BackColor = renk,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(48, 48), Location = new Point(24, 32)
            };
            using (var yol = new GraphicsPath())
            {
                yol.AddEllipse(0, 0, 48, 48);
                daire.Region = new Region(yol);
            }

            var lblBaslik = new Label
            {
                Text = baslik, AutoSize = true, Location = new Point(88, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Gorunum.Lacivert
            };

            var lblMetin = new Label
            {
                Text = metin, AutoSize = true, Location = new Point(88, 62),
                MaximumSize = new Size(genislik - 112, 0), ForeColor = Color.FromArgb(71, 85, 105)
            };
            int metinYuksekligi = lblMetin.GetPreferredSize(new Size(genislik - 112, 0)).Height;
            int icerik = Math.Max(62 + metinYuksekligi, 80) + 24;

            var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.FromArgb(243, 244, 246) };

            Button tamam = ButonYap(soru ? "Evet" : "Tamam", soru ? DialogResult.Yes : DialogResult.OK, true);
            tamam.Location = new Point(genislik - 24 - 100, 14);
            pnlAlt.Controls.Add(tamam);
            AcceptButton = tamam;

            if (soru)
            {
                Button hayir = ButonYap("Hayır", DialogResult.No, false);
                hayir.Location = new Point(genislik - 24 - 100 - 110, 14);
                pnlAlt.Controls.Add(hayir);
                CancelButton = hayir;
            }
            else
            {
                CancelButton = tamam;
            }

            Controls.Add(lblMetin);
            Controls.Add(lblBaslik);
            Controls.Add(daire);
            Controls.Add(pnlAlt);
            Controls.Add(serit);
            ClientSize = new Size(genislik, icerik + 64);

            Paint += (s, e) =>
            {
                using (var kalem = new Pen(Color.FromArgb(203, 213, 225)))
                    e.Graphics.DrawRectangle(kalem, 0, 0, Width - 1, Height - 1);
            };
            Gorunum.Guzellestir(this);
        }

        static Button ButonYap(string yazi, DialogResult sonuc, bool vurgulu)
        {
            var buton = new Button
            {
                Text = yazi, DialogResult = sonuc, Size = new Size(100, 36),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, UseVisualStyleBackColor = false,
                BackColor = vurgulu ? Gorunum.Yesil : Color.White,
                ForeColor = vurgulu ? Color.White : Color.FromArgb(51, 65, 85)
            };
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = vurgulu ? Color.FromArgb(21, 128, 61) : Color.FromArgb(226, 232, 240);
            return buton;
        }
    }
}
