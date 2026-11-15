namespace SporSalonuTakip
{
    partial class FrmAntrenorler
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
            // dgvAntrenorler tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvAntrenorlerBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvAntrenorlerSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvAntrenorlerAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvAntrenorlerBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvAntrenorlerBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvAntrenorlerBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvAntrenorlerBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvAntrenorlerBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvAntrenorlerSatir.BackColor = System.Drawing.Color.White;
            dgvAntrenorlerSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvAntrenorlerSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvAntrenorlerSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvAntrenorlerSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvAntrenorlerAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvAntrenorler = new System.Windows.Forms.DataGridView();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnDuzenle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrenorler)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAntrenorler
            // 
            this.dgvAntrenorler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAntrenorler.AllowUserToAddRows = false;
            this.dgvAntrenorler.AllowUserToDeleteRows = false;
            this.dgvAntrenorler.AllowUserToResizeRows = false;
            this.dgvAntrenorler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAntrenorler.BackgroundColor = System.Drawing.Color.White;
            this.dgvAntrenorler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAntrenorler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAntrenorler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAntrenorler.ColumnHeadersHeight = 40;
            this.dgvAntrenorler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAntrenorler.ColumnHeadersDefaultCellStyle = dgvAntrenorlerBaslik;
            this.dgvAntrenorler.DefaultCellStyle = dgvAntrenorlerSatir;
            this.dgvAntrenorler.AlternatingRowsDefaultCellStyle = dgvAntrenorlerAlternatif;
            this.dgvAntrenorler.EnableHeadersVisualStyles = false;
            this.dgvAntrenorler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvAntrenorler.MultiSelect = false;
            this.dgvAntrenorler.ReadOnly = true;
            this.dgvAntrenorler.RowHeadersVisible = false;
            this.dgvAntrenorler.RowTemplate.Height = 34;
            this.dgvAntrenorler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAntrenorler.Name = "dgvAntrenorler";
            this.dgvAntrenorler.TabIndex = 0;
            this.dgvAntrenorler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAntrenorler_CellDoubleClick);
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
            this.btnYeni.Text = "+ Yeni Antrenör";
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
            // FrmAntrenorler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Antrenörler";
            this.Controls.Add(this.dgvAntrenorler);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmAntrenorler";
            this.Load += new System.EventHandler(this.FrmAntrenorler_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAntrenorler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAntrenorler;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnSil;
    }
}
