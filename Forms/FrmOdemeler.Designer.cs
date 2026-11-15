namespace SporSalonuTakip
{
    partial class FrmOdemeler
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
            // dgvOdemeler tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvOdemelerBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvOdemelerSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvOdemelerAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvOdemelerBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvOdemelerBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvOdemelerBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvOdemelerBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvOdemelerBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvOdemelerSatir.BackColor = System.Drawing.Color.White;
            dgvOdemelerSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvOdemelerSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvOdemelerSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvOdemelerSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvOdemelerAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblToplam = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdemeler.AllowUserToAddRows = false;
            this.dgvOdemeler.AllowUserToDeleteRows = false;
            this.dgvOdemeler.AllowUserToResizeRows = false;
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdemeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOdemeler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOdemeler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOdemeler.ColumnHeadersHeight = 40;
            this.dgvOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOdemeler.ColumnHeadersDefaultCellStyle = dgvOdemelerBaslik;
            this.dgvOdemeler.DefaultCellStyle = dgvOdemelerSatir;
            this.dgvOdemeler.AlternatingRowsDefaultCellStyle = dgvOdemelerAlternatif;
            this.dgvOdemeler.EnableHeadersVisualStyles = false;
            this.dgvOdemeler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.RowHeadersVisible = false;
            this.dgvOdemeler.RowTemplate.Height = 34;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.TabIndex = 0;
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Size = new System.Drawing.Size(900, 60);
            this.pnlUst.Controls.Add(this.lblAra);
            this.pnlUst.Controls.Add(this.txtAra);
            this.pnlUst.Controls.Add(this.btnYeni);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.TabIndex = 1;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(15, 20);
            this.lblAra.Text = "Üye ara:";
            this.lblAra.Name = "lblAra";
            this.lblAra.TabIndex = 2;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(80, 17);
            this.txtAra.Size = new System.Drawing.Size(200, 25);
            this.txtAra.Name = "txtAra";
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.TabIndex = 3;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // btnYeni
            // 
            this.btnYeni.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnYeni.FlatAppearance.BorderSize = 0;
            this.btnYeni.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnYeni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeni.ForeColor = System.Drawing.Color.White;
            this.btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeni.Location = new System.Drawing.Point(300, 12);
            this.btnYeni.Size = new System.Drawing.Size(140, 36);
            this.btnYeni.Text = "+ Yeni Ödeme";
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.TabIndex = 4;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(187, 32, 32);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Location = new System.Drawing.Point(450, 12);
            this.btnSil.Size = new System.Drawing.Size(120, 36);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Name = "btnSil";
            this.btnSil.TabIndex = 5;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Size = new System.Drawing.Size(900, 32);
            this.pnlAlt.Controls.Add(this.lblToplam);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.TabIndex = 6;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblToplam.Location = new System.Drawing.Point(10, 6);
            this.lblToplam.Text = "Toplam: 0,00 TL";
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.TabIndex = 7;
            // 
            // FrmOdemeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Ödemeler";
            this.Controls.Add(this.dgvOdemeler);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlAlt);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmOdemeler";
            this.Load += new System.EventHandler(this.FrmOdemeler_Load);
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvOdemeler;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblToplam;
    }
}
