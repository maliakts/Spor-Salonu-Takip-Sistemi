namespace SporSalonuTakip
{
    partial class FrmPaketler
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
            // dgvPaketler tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvPaketlerBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvPaketlerSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvPaketlerAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvPaketlerBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvPaketlerBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvPaketlerBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvPaketlerBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvPaketlerBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvPaketlerSatir.BackColor = System.Drawing.Color.White;
            dgvPaketlerSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvPaketlerSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvPaketlerSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvPaketlerSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvPaketlerAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvPaketler = new System.Windows.Forms.DataGridView();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnDuzenle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaketler)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPaketler
            // 
            this.dgvPaketler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPaketler.AllowUserToAddRows = false;
            this.dgvPaketler.AllowUserToDeleteRows = false;
            this.dgvPaketler.AllowUserToResizeRows = false;
            this.dgvPaketler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaketler.BackgroundColor = System.Drawing.Color.White;
            this.dgvPaketler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPaketler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPaketler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPaketler.ColumnHeadersHeight = 40;
            this.dgvPaketler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPaketler.ColumnHeadersDefaultCellStyle = dgvPaketlerBaslik;
            this.dgvPaketler.DefaultCellStyle = dgvPaketlerSatir;
            this.dgvPaketler.AlternatingRowsDefaultCellStyle = dgvPaketlerAlternatif;
            this.dgvPaketler.EnableHeadersVisualStyles = false;
            this.dgvPaketler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvPaketler.MultiSelect = false;
            this.dgvPaketler.ReadOnly = true;
            this.dgvPaketler.RowHeadersVisible = false;
            this.dgvPaketler.RowTemplate.Height = 34;
            this.dgvPaketler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaketler.Name = "dgvPaketler";
            this.dgvPaketler.TabIndex = 0;
            this.dgvPaketler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPaketler_CellDoubleClick);
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Size = new System.Drawing.Size(900, 60);
            this.pnlUst.Controls.Add(this.btnYeni);
            this.pnlUst.Controls.Add(this.btnDuzenle);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.TabIndex = 1;
            // 
            // btnYeni
            // 
            this.btnYeni.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnYeni.FlatAppearance.BorderSize = 0;
            this.btnYeni.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnYeni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeni.ForeColor = System.Drawing.Color.White;
            this.btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeni.Location = new System.Drawing.Point(15, 12);
            this.btnYeni.Size = new System.Drawing.Size(140, 36);
            this.btnYeni.Text = "+ Yeni Paket";
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.TabIndex = 2;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnDuzenle
            // 
            this.btnDuzenle.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnDuzenle.FlatAppearance.BorderSize = 0;
            this.btnDuzenle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(85, 98, 118);
            this.btnDuzenle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuzenle.ForeColor = System.Drawing.Color.White;
            this.btnDuzenle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuzenle.Location = new System.Drawing.Point(165, 12);
            this.btnDuzenle.Size = new System.Drawing.Size(120, 36);
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.UseVisualStyleBackColor = false;
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.TabIndex = 3;
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(187, 32, 32);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Location = new System.Drawing.Point(295, 12);
            this.btnSil.Size = new System.Drawing.Size(120, 36);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Name = "btnSil";
            this.btnSil.TabIndex = 4;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // FrmPaketler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Paketler";
            this.Controls.Add(this.dgvPaketler);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmPaketler";
            this.Load += new System.EventHandler(this.FrmPaketler_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaketler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPaketler;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnSil;
    }
}
