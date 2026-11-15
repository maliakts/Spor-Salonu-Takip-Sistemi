namespace SporSalonuTakip
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnOzet = new System.Windows.Forms.Button();
            this.btnUyeler = new System.Windows.Forms.Button();
            this.btnPaketler = new System.Windows.Forms.Button();
            this.btnAntrenorler = new System.Windows.Forms.Button();
            this.btnOdemeler = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnYuz = new System.Windows.Forms.Button();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblSayfaBaslik = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnOzet);
            this.pnlMenu.Controls.Add(this.btnUyeler);
            this.pnlMenu.Controls.Add(this.btnPaketler);
            this.pnlMenu.Controls.Add(this.btnAntrenorler);
            this.pnlMenu.Controls.Add(this.btnOdemeler);
            this.pnlMenu.Controls.Add(this.btnRaporlar);
            this.pnlMenu.Controls.Add(this.btnYuz);
            this.pnlMenu.Controls.Add(this.lblLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(220, 681);
            this.pnlMenu.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(220, 80);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "💪 SPOR SALONU\r\nTakip Sistemi";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOzet
            // 
            this.btnOzet.FlatAppearance.BorderSize = 0;
            this.btnOzet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnOzet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOzet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnOzet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOzet.ForeColor = System.Drawing.Color.White;
            this.btnOzet.Location = new System.Drawing.Point(0, 100);
            this.btnOzet.Name = "btnOzet";
            this.btnOzet.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOzet.Size = new System.Drawing.Size(220, 46);
            this.btnOzet.TabIndex = 1;
            this.btnOzet.Text = "🏠   Genel Özet";
            this.btnOzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOzet.UseVisualStyleBackColor = true;
            this.btnOzet.Click += new System.EventHandler(this.btnOzet_Click);
            // 
            // btnUyeler
            // 
            this.btnUyeler.FlatAppearance.BorderSize = 0;
            this.btnUyeler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnUyeler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUyeler.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnUyeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUyeler.ForeColor = System.Drawing.Color.White;
            this.btnUyeler.Location = new System.Drawing.Point(0, 150);
            this.btnUyeler.Name = "btnUyeler";
            this.btnUyeler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnUyeler.Size = new System.Drawing.Size(220, 46);
            this.btnUyeler.TabIndex = 2;
            this.btnUyeler.Text = "👥   Üyeler";
            this.btnUyeler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUyeler.UseVisualStyleBackColor = true;
            this.btnUyeler.Click += new System.EventHandler(this.btnUyeler_Click);
            // 
            // btnPaketler
            // 
            this.btnPaketler.FlatAppearance.BorderSize = 0;
            this.btnPaketler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnPaketler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaketler.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnPaketler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaketler.ForeColor = System.Drawing.Color.White;
            this.btnPaketler.Location = new System.Drawing.Point(0, 200);
            this.btnPaketler.Name = "btnPaketler";
            this.btnPaketler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPaketler.Size = new System.Drawing.Size(220, 46);
            this.btnPaketler.TabIndex = 3;
            this.btnPaketler.Text = "📦   Paketler";
            this.btnPaketler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPaketler.UseVisualStyleBackColor = true;
            this.btnPaketler.Click += new System.EventHandler(this.btnPaketler_Click);
            // 
            // btnAntrenorler
            // 
            this.btnAntrenorler.FlatAppearance.BorderSize = 0;
            this.btnAntrenorler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnAntrenorler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAntrenorler.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnAntrenorler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAntrenorler.ForeColor = System.Drawing.Color.White;
            this.btnAntrenorler.Location = new System.Drawing.Point(0, 250);
            this.btnAntrenorler.Name = "btnAntrenorler";
            this.btnAntrenorler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAntrenorler.Size = new System.Drawing.Size(220, 46);
            this.btnAntrenorler.TabIndex = 4;
            this.btnAntrenorler.Text = "🏋   Antrenörler";
            this.btnAntrenorler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAntrenorler.UseVisualStyleBackColor = true;
            this.btnAntrenorler.Click += new System.EventHandler(this.btnAntrenorler_Click);
            // 
            // btnOdemeler
            // 
            this.btnOdemeler.FlatAppearance.BorderSize = 0;
            this.btnOdemeler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnOdemeler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeler.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnOdemeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeler.ForeColor = System.Drawing.Color.White;
            this.btnOdemeler.Location = new System.Drawing.Point(0, 300);
            this.btnOdemeler.Name = "btnOdemeler";
            this.btnOdemeler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOdemeler.Size = new System.Drawing.Size(220, 46);
            this.btnOdemeler.TabIndex = 5;
            this.btnOdemeler.Text = "💳   Ödemeler";
            this.btnOdemeler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdemeler.UseVisualStyleBackColor = true;
            this.btnOdemeler.Click += new System.EventHandler(this.btnOdemeler_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(0, 350);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRaporlar.Size = new System.Drawing.Size(220, 46);
            this.btnRaporlar.TabIndex = 6;
            this.btnRaporlar.Text = "📊   Raporlar";
            this.btnRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnYuz
            // 
            this.btnYuz.FlatAppearance.BorderSize = 0;
            this.btnYuz.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnYuz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYuz.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnYuz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYuz.ForeColor = System.Drawing.Color.White;
            this.btnYuz.Location = new System.Drawing.Point(0, 400);
            this.btnYuz.Name = "btnYuz";
            this.btnYuz.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnYuz.Size = new System.Drawing.Size(220, 46);
            this.btnYuz.TabIndex = 7;
            this.btnYuz.Text = "📷   Yüz ile Giriş";
            this.btnYuz.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnYuz.UseVisualStyleBackColor = true;
            this.btnYuz.Click += new System.EventHandler(this.btnYuz_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(252, 165, 165);
            this.btnCikis.Location = new System.Drawing.Point(0, 625);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCikis.Size = new System.Drawing.Size(220, 46);
            this.btnCikis.TabIndex = 10;
            this.btnCikis.Text = "🚪   Çıkış";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Controls.Add(this.lblSayfaBaslik);
            this.pnlUst.Controls.Add(this.lblTarih);
            this.pnlUst.Controls.Add(this.pnlCizgi);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(220, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(964, 60);
            this.pnlUst.TabIndex = 1;
            // 
            // lblSayfaBaslik
            // 
            this.lblSayfaBaslik.AutoSize = true;
            this.lblSayfaBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSayfaBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSayfaBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Size = new System.Drawing.Size(118, 28);
            this.lblSayfaBaslik.TabIndex = 0;
            this.lblSayfaBaslik.Text = "Genel Özet";
            // 
            // lblTarih
            // 
            this.lblTarih.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTarih.Location = new System.Drawing.Point(624, 18);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(320, 24);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCizgi
            // 
            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlCizgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(964, 1);
            this.pnlCizgi.TabIndex = 2;
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(220, 60);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(20);
            this.pnlIcerik.Size = new System.Drawing.Size(964, 621);
            this.pnlIcerik.TabIndex = 2;
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Spor Salonu Takip";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnOzet;
        private System.Windows.Forms.Button btnUyeler;
        private System.Windows.Forms.Button btnPaketler;
        private System.Windows.Forms.Button btnAntrenorler;
        private System.Windows.Forms.Button btnOdemeler;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnYuz;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblSayfaBaslik;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Panel pnlCizgi;
    }
}
