using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    /// <summary>Görevli üye numarasını yazar, Giriş ya da Çıkış butonuna basar.</summary>
    public class FrmGirisCikis : Form
    {
        readonly TextBox txtNo = new TextBox();
        readonly Label lblBilgi = new Label();
        readonly Label lblSayi = new Label();
        readonly DataGridView dgv = new DataGridView();

        public FrmGirisCikis()
        {
            Text = "Giriş - Çıkış";
            Font = new Font("Segoe UI", 10F);
            BackColor = Gorunum.Sayfa;
            ClientSize = new Size(900, 560);

            // Üst bölüm: ortada büyük üye numarası kutusu ve butonlar, altında sonuç şeridi
            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 300, BackColor = Color.White };
            var pnlOrta = new Panel { Size = new Size(420, 210), BackColor = Color.White };

            var lblNo = new Label
            {
                Text = "Üye Numarası", Bounds = new Rectangle(0, 14, 420, 34),
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            };
            txtNo.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            txtNo.TextAlign = HorizontalAlignment.Center;
            txtNo.MaxLength = 6;
            txtNo.Location = new Point(40, 56);
            txtNo.Width = 340;

            Button btnGiris = Buton("Giriş", 40, Gorunum.Yesil);
            Button btnCikis = Buton("Çıkış", 215, Color.FromArgb(220, 38, 38));
            pnlOrta.Controls.AddRange(new Control[] { lblNo, txtNo, btnGiris, btnCikis });

            lblBilgi.Dock = DockStyle.Bottom;
            lblBilgi.Height = 54;
            lblBilgi.TextAlign = ContentAlignment.MiddleCenter;
            lblBilgi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBilgi.Text = "Üye numarasını yazın.";

            lblSayi.Dock = DockStyle.Bottom;
            lblSayi.Height = 30;
            lblSayi.TextAlign = ContentAlignment.MiddleCenter;
            lblSayi.ForeColor = Gorunum.Gri;

            pnlUst.Controls.Add(pnlOrta);
            pnlUst.Controls.Add(lblBilgi);
            pnlUst.Controls.Add(lblSayi);
            pnlUst.SizeChanged += (s, e) => pnlOrta.Left = (pnlUst.Width - pnlOrta.Width) / 2;

            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            Controls.Add(dgv);
            Controls.Add(pnlUst);

            btnGiris.Click += (s, e) => Kaydet(true);
            btnCikis.Click += (s, e) => Kaydet(false);
            AcceptButton = btnGiris;   // Enter tuşu = Giriş

            Gorunum.FormuGuzellestir(this);
            Load += (s, e) => { Gorunum.TabloAyarla(dgv); Listele(); txtNo.Focus(); };
        }

        static Button Buton(string yazi, int x, Color renk)
        {
            var b = new Button
            {
                Text = yazi, Location = new Point(x, 136), Size = new Size(165, 58),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, BackColor = renk, ForeColor = Color.White,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        void Listele()
        {
            try
            {
                DataTable t = GirisServisi.Bugun();
                dgv.DataSource = t;
                lblSayi.Text = "Şu an içeride: " + t.Select("Durum = 'İÇERİDE'").Length + " kişi   •   Bugünkü giriş: " + t.Rows.Count;
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        void Kaydet(bool giris)
        {
            int no;
            if (!int.TryParse(txtNo.Text.Trim(), out no)) { Yaz("Geçerli bir üye numarası yazın.", false); return; }

            try
            {
                DataRow uye = GirisServisi.Uye(no);
                if (uye == null) { Yaz("Bu numarada üye yok.", false); return; }

                string ad = uye["AdSoyad"].ToString();
                string durum = uye["Durum"].ToString();
                int id = (int)uye["UyeID"];
                bool iceride = GirisServisi.Iceride(id);

                if (giris)
                {
                    if (iceride) Yaz(ad + " zaten içeride.", false);
                    else if (durum != "AKTİF" && durum != "YAKINDA BİTECEK") Yaz(ad + " giriş yapamaz: " + durum, false);
                    else
                    {
                        GirisServisi.GirisYap(id);
                        Yaz(ad + " giriş yaptı. Üyelik: " + durum + ", bitiş: " + Convert.ToDateTime(uye["BitisTarihi"]).ToString("dd.MM.yyyy"), true);
                    }
                }
                else
                {
                    if (!iceride) Yaz(ad + " içeride görünmüyor.", false);
                    else { GirisServisi.CikisYap(id); Yaz(ad + " çıkış yaptı.", true); }
                }

                Listele();
                txtNo.SelectAll();
                txtNo.Focus();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        }

        void Yaz(string metin, bool basarili)
        {
            lblBilgi.Text = metin;
            lblBilgi.ForeColor = basarili ? Gorunum.Yesil : Color.FromArgb(220, 38, 38);
            lblBilgi.BackColor = basarili ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
        }
    }
}
