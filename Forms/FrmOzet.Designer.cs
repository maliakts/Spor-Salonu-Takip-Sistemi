namespace SporSalonuTakip
{
    partial class FrmOzet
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
            // dgvTakip tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvTakipBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTakipSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTakipAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvTakipBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvTakipBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvTakipBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvTakipBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvTakipBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvTakipSatir.BackColor = System.Drawing.Color.White;
            dgvTakipSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvTakipSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvTakipSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvTakipSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvTakipAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvTakip = new System.Windows.Forms.DataGridView();
            this.lblListe = new System.Windows.Forms.Label();
            this.flpKartlar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlToplam = new System.Windows.Forms.Panel();
            this.pnlToplamSerit = new System.Windows.Forms.Panel();
            this.lblToplamBaslik = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.pnlAktif = new System.Windows.Forms.Panel();
            this.pnlAktifSerit = new System.Windows.Forms.Panel();
            this.lblAktifBaslik = new System.Windows.Forms.Label();
            this.lblAktif = new System.Windows.Forms.Label();
            this.pnlYakinda = new System.Windows.Forms.Panel();
            this.pnlYakindaSerit = new System.Windows.Forms.Panel();
            this.lblYakindaBaslik = new System.Windows.Forms.Label();
            this.lblYakinda = new System.Windows.Forms.Label();
            this.pnlDolmus = new System.Windows.Forms.Panel();
            this.pnlDolmusSerit = new System.Windows.Forms.Panel();
            this.lblDolmusBaslik = new System.Windows.Forms.Label();
            this.lblDolmus = new System.Windows.Forms.Label();
            this.pnlGelir = new System.Windows.Forms.Panel();
            this.pnlGelirSerit = new System.Windows.Forms.Panel();
            this.lblGelirBaslik = new System.Windows.Forms.Label();
            this.lblGelir = new System.Windows.Forms.Label();
            this.pnlAntrenor = new System.Windows.Forms.Panel();
            this.pnlAntrenorSerit = new System.Windows.Forms.Panel();
            this.lblAntrenorBaslik = new System.Windows.Forms.Label();
            this.lblAntrenor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakip)).BeginInit();
            this.flpKartlar.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTakip
            // 
            this.dgvTakip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTakip.AllowUserToAddRows = false;
            this.dgvTakip.AllowUserToDeleteRows = false;
            this.dgvTakip.AllowUserToResizeRows = false;
            this.dgvTakip.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTakip.BackgroundColor = System.Drawing.Color.White;
            this.dgvTakip.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTakip.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTakip.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTakip.ColumnHeadersHeight = 40;
            this.dgvTakip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTakip.ColumnHeadersDefaultCellStyle = dgvTakipBaslik;
            this.dgvTakip.DefaultCellStyle = dgvTakipSatir;
            this.dgvTakip.AlternatingRowsDefaultCellStyle = dgvTakipAlternatif;
            this.dgvTakip.EnableHeadersVisualStyles = false;
            this.dgvTakip.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvTakip.MultiSelect = false;
            this.dgvTakip.ReadOnly = true;
            this.dgvTakip.RowHeadersVisible = false;
            this.dgvTakip.RowTemplate.Height = 34;
            this.dgvTakip.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTakip.Name = "dgvTakip";
            this.dgvTakip.TabIndex = 0;
            // 
            // lblListe
            // 
            this.lblListe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListe.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblListe.Size = new System.Drawing.Size(900, 40);
            this.lblListe.Text = "⚠  Takip edilmesi gereken üyeler (7 gün içinde bitecek veya süresi dolmuş)";
            this.lblListe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblListe.Name = "lblListe";
            this.lblListe.TabIndex = 1;
            // 
            // flpKartlar
            // 
            this.flpKartlar.Controls.Add(this.pnlToplam);
            this.flpKartlar.Controls.Add(this.pnlAktif);
            this.flpKartlar.Controls.Add(this.pnlYakinda);
            this.flpKartlar.Controls.Add(this.pnlDolmus);
            this.flpKartlar.Controls.Add(this.pnlGelir);
            this.flpKartlar.Controls.Add(this.pnlAntrenor);
            this.flpKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKartlar.Size = new System.Drawing.Size(900, 120);
            this.flpKartlar.Name = "flpKartlar";
            this.flpKartlar.TabIndex = 2;
            // 
            // pnlToplam  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlToplam.BackColor = System.Drawing.Color.White;
            this.pnlToplam.Controls.Add(this.lblToplam);
            this.pnlToplam.Controls.Add(this.lblToplamBaslik);
            this.pnlToplam.Controls.Add(this.pnlToplamSerit);
            this.pnlToplam.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlToplamSerit
            // 
            this.pnlToplamSerit.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlToplamSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlToplamSerit.Name = "pnlToplamSerit";
            this.pnlToplamSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblToplamBaslik
            // 
            this.lblToplamBaslik.AutoSize = true;
            this.lblToplamBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblToplamBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblToplamBaslik.Name = "lblToplamBaslik";
            this.lblToplamBaslik.Text = "Toplam Üye";
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblToplam.Location = new System.Drawing.Point(16, 42);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Text = "0";
            // 
            // pnlAktif  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlAktif.BackColor = System.Drawing.Color.White;
            this.pnlAktif.Controls.Add(this.lblAktif);
            this.pnlAktif.Controls.Add(this.lblAktifBaslik);
            this.pnlAktif.Controls.Add(this.pnlAktifSerit);
            this.pnlAktif.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlAktif.Name = "pnlAktif";
            this.pnlAktif.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlAktifSerit
            // 
            this.pnlAktifSerit.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.pnlAktifSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAktifSerit.Name = "pnlAktifSerit";
            this.pnlAktifSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblAktifBaslik
            // 
            this.lblAktifBaslik.AutoSize = true;
            this.lblAktifBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAktifBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblAktifBaslik.Name = "lblAktifBaslik";
            this.lblAktifBaslik.Text = "Aktif Üye";
            // 
            // lblAktif
            // 
            this.lblAktif.AutoSize = true;
            this.lblAktif.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAktif.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblAktif.Location = new System.Drawing.Point(16, 42);
            this.lblAktif.Name = "lblAktif";
            this.lblAktif.Text = "0";
            // 
            // pnlYakinda  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlYakinda.BackColor = System.Drawing.Color.White;
            this.pnlYakinda.Controls.Add(this.lblYakinda);
            this.pnlYakinda.Controls.Add(this.lblYakindaBaslik);
            this.pnlYakinda.Controls.Add(this.pnlYakindaSerit);
            this.pnlYakinda.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlYakinda.Name = "pnlYakinda";
            this.pnlYakinda.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlYakindaSerit
            // 
            this.pnlYakindaSerit.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.pnlYakindaSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlYakindaSerit.Name = "pnlYakindaSerit";
            this.pnlYakindaSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblYakindaBaslik
            // 
            this.lblYakindaBaslik.AutoSize = true;
            this.lblYakindaBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblYakindaBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblYakindaBaslik.Name = "lblYakindaBaslik";
            this.lblYakindaBaslik.Text = "Yakında Bitecek";
            // 
            // lblYakinda
            // 
            this.lblYakinda.AutoSize = true;
            this.lblYakinda.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblYakinda.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblYakinda.Location = new System.Drawing.Point(16, 42);
            this.lblYakinda.Name = "lblYakinda";
            this.lblYakinda.Text = "0";
            // 
            // pnlDolmus  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlDolmus.BackColor = System.Drawing.Color.White;
            this.pnlDolmus.Controls.Add(this.lblDolmus);
            this.pnlDolmus.Controls.Add(this.lblDolmusBaslik);
            this.pnlDolmus.Controls.Add(this.pnlDolmusSerit);
            this.pnlDolmus.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlDolmus.Name = "pnlDolmus";
            this.pnlDolmus.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlDolmusSerit
            // 
            this.pnlDolmusSerit.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.pnlDolmusSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDolmusSerit.Name = "pnlDolmusSerit";
            this.pnlDolmusSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblDolmusBaslik
            // 
            this.lblDolmusBaslik.AutoSize = true;
            this.lblDolmusBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDolmusBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblDolmusBaslik.Name = "lblDolmusBaslik";
            this.lblDolmusBaslik.Text = "Süresi Dolmuş";
            // 
            // lblDolmus
            // 
            this.lblDolmus.AutoSize = true;
            this.lblDolmus.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDolmus.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblDolmus.Location = new System.Drawing.Point(16, 42);
            this.lblDolmus.Name = "lblDolmus";
            this.lblDolmus.Text = "0";
            // 
            // pnlGelir  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlGelir.BackColor = System.Drawing.Color.White;
            this.pnlGelir.Controls.Add(this.lblGelir);
            this.pnlGelir.Controls.Add(this.lblGelirBaslik);
            this.pnlGelir.Controls.Add(this.pnlGelirSerit);
            this.pnlGelir.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlGelir.Name = "pnlGelir";
            this.pnlGelir.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlGelirSerit
            // 
            this.pnlGelirSerit.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.pnlGelirSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlGelirSerit.Name = "pnlGelirSerit";
            this.pnlGelirSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblGelirBaslik
            // 
            this.lblGelirBaslik.AutoSize = true;
            this.lblGelirBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGelirBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblGelirBaslik.Name = "lblGelirBaslik";
            this.lblGelirBaslik.Text = "Bu Ay Gelir";
            // 
            // lblGelir
            // 
            this.lblGelir.AutoSize = true;
            this.lblGelir.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGelir.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.lblGelir.Location = new System.Drawing.Point(16, 42);
            this.lblGelir.Name = "lblGelir";
            this.lblGelir.Text = "0,00 TL";
            // 
            // pnlAntrenor  (kart: beyaz kutu + solda renkli şerit)
            // 
            this.pnlAntrenor.BackColor = System.Drawing.Color.White;
            this.pnlAntrenor.Controls.Add(this.lblAntrenor);
            this.pnlAntrenor.Controls.Add(this.lblAntrenorBaslik);
            this.pnlAntrenor.Controls.Add(this.pnlAntrenorSerit);
            this.pnlAntrenor.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlAntrenor.Name = "pnlAntrenor";
            this.pnlAntrenor.Size = new System.Drawing.Size(200, 100);
            // 
            // pnlAntrenorSerit
            // 
            this.pnlAntrenorSerit.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.pnlAntrenorSerit.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAntrenorSerit.Name = "pnlAntrenorSerit";
            this.pnlAntrenorSerit.Size = new System.Drawing.Size(6, 100);
            // 
            // lblAntrenorBaslik
            // 
            this.lblAntrenorBaslik.AutoSize = true;
            this.lblAntrenorBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAntrenorBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblAntrenorBaslik.Name = "lblAntrenorBaslik";
            this.lblAntrenorBaslik.Text = "Aktif Antrenör";
            // 
            // lblAntrenor
            // 
            this.lblAntrenor.AutoSize = true;
            this.lblAntrenor.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAntrenor.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAntrenor.Location = new System.Drawing.Point(16, 42);
            this.lblAntrenor.Name = "lblAntrenor";
            this.lblAntrenor.Text = "0";
            // 
            // FrmOzet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Genel Özet";
            this.Controls.Add(this.dgvTakip);
            this.Controls.Add(this.lblListe);
            this.Controls.Add(this.flpKartlar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmOzet";
            this.Load += new System.EventHandler(this.FrmOzet_Load);
            this.flpKartlar.ResumeLayout(false);
            this.flpKartlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakip)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTakip;
        private System.Windows.Forms.Label lblListe;
        private System.Windows.Forms.FlowLayoutPanel flpKartlar;
        private System.Windows.Forms.Panel pnlToplam;
        private System.Windows.Forms.Panel pnlToplamSerit;
        private System.Windows.Forms.Label lblToplamBaslik;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Panel pnlAktif;
        private System.Windows.Forms.Panel pnlAktifSerit;
        private System.Windows.Forms.Label lblAktifBaslik;
        private System.Windows.Forms.Label lblAktif;
        private System.Windows.Forms.Panel pnlYakinda;
        private System.Windows.Forms.Panel pnlYakindaSerit;
        private System.Windows.Forms.Label lblYakindaBaslik;
        private System.Windows.Forms.Label lblYakinda;
        private System.Windows.Forms.Panel pnlDolmus;
        private System.Windows.Forms.Panel pnlDolmusSerit;
        private System.Windows.Forms.Label lblDolmusBaslik;
        private System.Windows.Forms.Label lblDolmus;
        private System.Windows.Forms.Panel pnlGelir;
        private System.Windows.Forms.Panel pnlGelirSerit;
        private System.Windows.Forms.Label lblGelirBaslik;
        private System.Windows.Forms.Label lblGelir;
        private System.Windows.Forms.Panel pnlAntrenor;
        private System.Windows.Forms.Panel pnlAntrenorSerit;
        private System.Windows.Forms.Label lblAntrenorBaslik;
        private System.Windows.Forms.Label lblAntrenor;
    }
}
