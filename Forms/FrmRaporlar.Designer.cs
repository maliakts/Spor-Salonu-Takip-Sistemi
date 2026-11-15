namespace SporSalonuTakip
{
    partial class FrmRaporlar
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
            // dgvGelir tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvGelirBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvGelirSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvGelirAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvGelirBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvGelirBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvGelirBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvGelirBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvGelirBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvGelirSatir.BackColor = System.Drawing.Color.White;
            dgvGelirSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvGelirSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvGelirSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvGelirSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvGelirAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            // dgvPaket tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvPaketBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvPaketSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvPaketAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvPaketBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvPaketBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvPaketBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvPaketBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvPaketBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvPaketSatir.BackColor = System.Drawing.Color.White;
            dgvPaketSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvPaketSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvPaketSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvPaketSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvPaketAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.tabRaporlar = new System.Windows.Forms.TabControl();
            this.tabGelir = new System.Windows.Forms.TabPage();
            this.dgvGelir = new System.Windows.Forms.DataGridView();
            this.pnlGelirUst = new System.Windows.Forms.Panel();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnGoster = new System.Windows.Forms.Button();
            this.pnlGelirAlt = new System.Windows.Forms.Panel();
            this.lblToplamGelir = new System.Windows.Forms.Label();
            this.tabPaket = new System.Windows.Forms.TabPage();
            this.dgvPaket = new System.Windows.Forms.DataGridView();
            this.tabRaporlar.SuspendLayout();
            this.tabGelir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGelir)).BeginInit();
            this.pnlGelirUst.SuspendLayout();
            this.pnlGelirAlt.SuspendLayout();
            this.tabPaket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaket)).BeginInit();
            this.SuspendLayout();
            // 
            // tabRaporlar
            // 
            this.tabRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabRaporlar.Controls.Add(this.tabGelir);
            this.tabRaporlar.Controls.Add(this.tabPaket);
            this.tabRaporlar.Name = "tabRaporlar";
            this.tabRaporlar.TabIndex = 0;
            // 
            // tabGelir
            // 
            this.tabGelir.Padding = new System.Windows.Forms.Padding(3);
            this.tabGelir.Text = "Gelir Raporu";
            this.tabGelir.UseVisualStyleBackColor = true;
            this.tabGelir.Controls.Add(this.dgvGelir);
            this.tabGelir.Controls.Add(this.pnlGelirUst);
            this.tabGelir.Controls.Add(this.pnlGelirAlt);
            this.tabGelir.Name = "tabGelir";
            this.tabGelir.TabIndex = 1;
            // 
            // dgvGelir
            // 
            this.dgvGelir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGelir.AllowUserToAddRows = false;
            this.dgvGelir.AllowUserToDeleteRows = false;
            this.dgvGelir.AllowUserToResizeRows = false;
            this.dgvGelir.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGelir.BackgroundColor = System.Drawing.Color.White;
            this.dgvGelir.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGelir.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGelir.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvGelir.ColumnHeadersHeight = 40;
            this.dgvGelir.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGelir.ColumnHeadersDefaultCellStyle = dgvGelirBaslik;
            this.dgvGelir.DefaultCellStyle = dgvGelirSatir;
            this.dgvGelir.AlternatingRowsDefaultCellStyle = dgvGelirAlternatif;
            this.dgvGelir.EnableHeadersVisualStyles = false;
            this.dgvGelir.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvGelir.MultiSelect = false;
            this.dgvGelir.ReadOnly = true;
            this.dgvGelir.RowHeadersVisible = false;
            this.dgvGelir.RowTemplate.Height = 34;
            this.dgvGelir.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGelir.Name = "dgvGelir";
            this.dgvGelir.TabIndex = 2;
            // 
            // pnlGelirUst
            // 
            this.pnlGelirUst.BackColor = System.Drawing.Color.White;
            this.pnlGelirUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGelirUst.Size = new System.Drawing.Size(900, 60);
            this.pnlGelirUst.Controls.Add(this.lblBaslangic);
            this.pnlGelirUst.Controls.Add(this.dtpBaslangic);
            this.pnlGelirUst.Controls.Add(this.lblBitis);
            this.pnlGelirUst.Controls.Add(this.dtpBitis);
            this.pnlGelirUst.Controls.Add(this.btnGoster);
            this.pnlGelirUst.Name = "pnlGelirUst";
            this.pnlGelirUst.TabIndex = 3;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(10, 20);
            this.lblBaslangic.Text = "Başlangıç:";
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.TabIndex = 4;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(85, 17);
            this.dtpBaslangic.Size = new System.Drawing.Size(140, 25);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.TabIndex = 5;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(245, 20);
            this.lblBitis.Text = "Bitiş:";
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.TabIndex = 6;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(290, 17);
            this.dtpBitis.Size = new System.Drawing.Size(140, 25);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.TabIndex = 7;
            // 
            // btnGoster
            // 
            this.btnGoster.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGoster.FlatAppearance.BorderSize = 0;
            this.btnGoster.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoster.ForeColor = System.Drawing.Color.White;
            this.btnGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoster.Location = new System.Drawing.Point(450, 12);
            this.btnGoster.Size = new System.Drawing.Size(120, 36);
            this.btnGoster.Text = "Göster";
            this.btnGoster.UseVisualStyleBackColor = false;
            this.btnGoster.Name = "btnGoster";
            this.btnGoster.TabIndex = 8;
            this.btnGoster.Click += new System.EventHandler(this.btnGoster_Click);
            // 
            // pnlGelirAlt
            // 
            this.pnlGelirAlt.BackColor = System.Drawing.Color.White;
            this.pnlGelirAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlGelirAlt.Size = new System.Drawing.Size(900, 32);
            this.pnlGelirAlt.Controls.Add(this.lblToplamGelir);
            this.pnlGelirAlt.Name = "pnlGelirAlt";
            this.pnlGelirAlt.TabIndex = 9;
            // 
            // lblToplamGelir
            // 
            this.lblToplamGelir.AutoSize = true;
            this.lblToplamGelir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblToplamGelir.Location = new System.Drawing.Point(10, 6);
            this.lblToplamGelir.Text = "Toplam gelir: 0,00 TL";
            this.lblToplamGelir.Name = "lblToplamGelir";
            this.lblToplamGelir.TabIndex = 10;
            // 
            // tabPaket
            // 
            this.tabPaket.Padding = new System.Windows.Forms.Padding(3);
            this.tabPaket.Text = "Paket Raporu";
            this.tabPaket.UseVisualStyleBackColor = true;
            this.tabPaket.Controls.Add(this.dgvPaket);
            this.tabPaket.Name = "tabPaket";
            this.tabPaket.TabIndex = 11;
            // 
            // dgvPaket
            // 
            this.dgvPaket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPaket.AllowUserToAddRows = false;
            this.dgvPaket.AllowUserToDeleteRows = false;
            this.dgvPaket.AllowUserToResizeRows = false;
            this.dgvPaket.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaket.BackgroundColor = System.Drawing.Color.White;
            this.dgvPaket.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPaket.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPaket.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPaket.ColumnHeadersHeight = 40;
            this.dgvPaket.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPaket.ColumnHeadersDefaultCellStyle = dgvPaketBaslik;
            this.dgvPaket.DefaultCellStyle = dgvPaketSatir;
            this.dgvPaket.AlternatingRowsDefaultCellStyle = dgvPaketAlternatif;
            this.dgvPaket.EnableHeadersVisualStyles = false;
            this.dgvPaket.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvPaket.MultiSelect = false;
            this.dgvPaket.ReadOnly = true;
            this.dgvPaket.RowHeadersVisible = false;
            this.dgvPaket.RowTemplate.Height = 34;
            this.dgvPaket.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaket.Name = "dgvPaket";
            this.dgvPaket.TabIndex = 12;
            // 
            // FrmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Raporlar";
            this.Controls.Add(this.tabRaporlar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmRaporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaket)).EndInit();
            this.tabPaket.ResumeLayout(false);
            this.tabPaket.PerformLayout();
            this.pnlGelirAlt.ResumeLayout(false);
            this.pnlGelirAlt.PerformLayout();
            this.pnlGelirUst.ResumeLayout(false);
            this.pnlGelirUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGelir)).EndInit();
            this.tabGelir.ResumeLayout(false);
            this.tabGelir.PerformLayout();
            this.tabRaporlar.ResumeLayout(false);
            this.tabRaporlar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabRaporlar;
        private System.Windows.Forms.TabPage tabGelir;
        private System.Windows.Forms.DataGridView dgvGelir;
        private System.Windows.Forms.Panel pnlGelirUst;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnGoster;
        private System.Windows.Forms.Panel pnlGelirAlt;
        private System.Windows.Forms.Label lblToplamGelir;
        private System.Windows.Forms.TabPage tabPaket;
        private System.Windows.Forms.DataGridView dgvPaket;
    }
}
