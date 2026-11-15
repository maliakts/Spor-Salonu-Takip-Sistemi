namespace SporSalonuTakip
{
    partial class FrmUyeler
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
            // dgvUyeler tablo stilleri (başlık, satır, alternatif satır)
            System.Windows.Forms.DataGridViewCellStyle dgvUyelerBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvUyelerSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvUyelerAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            dgvUyelerBaslik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvUyelerBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            dgvUyelerBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            dgvUyelerBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvUyelerBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvUyelerSatir.BackColor = System.Drawing.Color.White;
            dgvUyelerSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvUyelerSatir.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dgvUyelerSatir.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvUyelerSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvUyelerAlternatif.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvUyeler = new System.Windows.Forms.DataGridView();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnDuzenle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnYuz = new System.Windows.Forms.Button();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUyeler
            // 
            this.dgvUyeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUyeler.AllowUserToAddRows = false;
            this.dgvUyeler.AllowUserToDeleteRows = false;
            this.dgvUyeler.AllowUserToResizeRows = false;
            this.dgvUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUyeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUyeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUyeler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUyeler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvUyeler.ColumnHeadersHeight = 40;
            this.dgvUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUyeler.ColumnHeadersDefaultCellStyle = dgvUyelerBaslik;
            this.dgvUyeler.DefaultCellStyle = dgvUyelerSatir;
            this.dgvUyeler.AlternatingRowsDefaultCellStyle = dgvUyelerAlternatif;
            this.dgvUyeler.EnableHeadersVisualStyles = false;
            this.dgvUyeler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvUyeler.MultiSelect = false;
            this.dgvUyeler.ReadOnly = true;
            this.dgvUyeler.RowHeadersVisible = false;
            this.dgvUyeler.RowTemplate.Height = 34;
            this.dgvUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUyeler.Name = "dgvUyeler";
            this.dgvUyeler.TabIndex = 0;
            this.dgvUyeler.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUyeler_CellDoubleClick);
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Size = new System.Drawing.Size(900, 60);
            this.pnlUst.Controls.Add(this.lblAra);
            this.pnlUst.Controls.Add(this.txtAra);
            this.pnlUst.Controls.Add(this.lblDurum);
            this.pnlUst.Controls.Add(this.cmbDurum);
            this.pnlUst.Controls.Add(this.btnYeni);
            this.pnlUst.Controls.Add(this.btnDuzenle);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Controls.Add(this.btnYuz);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.TabIndex = 1;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(15, 20);
            this.lblAra.Text = "Ara:";
            this.lblAra.Name = "lblAra";
            this.lblAra.TabIndex = 2;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(55, 17);
            this.txtAra.Size = new System.Drawing.Size(200, 25);
            this.txtAra.Name = "txtAra";
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.TabIndex = 3;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(270, 20);
            this.lblDurum.Text = "Durum:";
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.TabIndex = 4;
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] {
            "Tümü",
            "AKTİF",
            "YAKINDA BİTECEK",
            "SÜRESİ DOLMUŞ",
            "PASİF"});
            this.cmbDurum.Location = new System.Drawing.Point(330, 17);
            this.cmbDurum.Size = new System.Drawing.Size(170, 25);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.TabIndex = 5;
            this.cmbDurum.SelectedIndexChanged += new System.EventHandler(this.cmbDurum_SelectedIndexChanged);
            // 
            // btnYeni
            // 
            this.btnYeni.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnYeni.FlatAppearance.BorderSize = 0;
            this.btnYeni.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnYeni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeni.ForeColor = System.Drawing.Color.White;
            this.btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeni.Location = new System.Drawing.Point(520, 12);
            this.btnYeni.Size = new System.Drawing.Size(120, 36);
            this.btnYeni.Text = "+ Yeni Üye";
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.TabIndex = 6;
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
            this.btnDuzenle.Location = new System.Drawing.Point(650, 12);
            this.btnDuzenle.Size = new System.Drawing.Size(120, 36);
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.UseVisualStyleBackColor = false;
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.TabIndex = 7;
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
            this.btnSil.Location = new System.Drawing.Point(780, 12);
            this.btnSil.Size = new System.Drawing.Size(120, 36);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Name = "btnSil";
            this.btnSil.TabIndex = 8;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnYuz
            // 
            this.btnYuz.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnYuz.FlatAppearance.BorderSize = 0;
            this.btnYuz.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(105, 49, 201);
            this.btnYuz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYuz.ForeColor = System.Drawing.Color.White;
            this.btnYuz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYuz.Location = new System.Drawing.Point(910, 12);
            this.btnYuz.Size = new System.Drawing.Size(140, 36);
            this.btnYuz.Text = "📷 Yüz Kaydet";
            this.btnYuz.UseVisualStyleBackColor = false;
            this.btnYuz.Name = "btnYuz";
            this.btnYuz.TabIndex = 11;
            this.btnYuz.Click += new System.EventHandler(this.btnYuz_Click);
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Size = new System.Drawing.Size(900, 32);
            this.pnlAlt.Controls.Add(this.lblKayitSayisi);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.TabIndex = 9;
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.AutoSize = true;
            this.lblKayitSayisi.Location = new System.Drawing.Point(10, 6);
            this.lblKayitSayisi.Text = "0 üye";
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.TabIndex = 10;
            // 
            // FrmUyeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Üyeler";
            this.Controls.Add(this.dgvUyeler);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlAlt);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmUyeler";
            this.Load += new System.EventHandler(this.FrmUyeler_Load);
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvUyeler;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnYuz;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblKayitSayisi;
    }
}
