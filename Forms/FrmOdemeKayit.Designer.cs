namespace SporSalonuTakip
{
    partial class FrmOdemeKayit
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
            this.lblUye = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.lblYontem = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.cmbUye = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.numTutar = new System.Windows.Forms.NumericUpDown();
            this.cmbYontem = new System.Windows.Forms.ComboBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUye
            // 
            this.lblUye.AutoSize = true;
            this.lblUye.Location = new System.Drawing.Point(20, 23);
            this.lblUye.Text = "Üye:";
            this.lblUye.Name = "lblUye";
            this.lblUye.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUye.TabIndex = 0;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(20, 63);
            this.lblTarih.Text = "Tarih:";
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTarih.TabIndex = 1;
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(20, 103);
            this.lblTutar.Text = "Tutar (TL):";
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTutar.TabIndex = 2;
            // 
            // lblYontem
            // 
            this.lblYontem.AutoSize = true;
            this.lblYontem.Location = new System.Drawing.Point(20, 143);
            this.lblYontem.Text = "Yöntem:";
            this.lblYontem.Name = "lblYontem";
            this.lblYontem.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblYontem.TabIndex = 3;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 183);
            this.lblAciklama.Text = "Açıklama:";
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAciklama.TabIndex = 4;
            // 
            // cmbUye
            // 
            this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUye.FormattingEnabled = true;
            this.cmbUye.Location = new System.Drawing.Point(140, 20);
            this.cmbUye.Size = new System.Drawing.Size(270, 25);
            this.cmbUye.Name = "cmbUye";
            this.cmbUye.TabIndex = 5;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(140, 60);
            this.dtpTarih.Size = new System.Drawing.Size(270, 25);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.TabIndex = 6;
            // 
            // numTutar
            // 
            this.numTutar.DecimalPlaces = 2;
            this.numTutar.Location = new System.Drawing.Point(140, 100);
            this.numTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0});
            this.numTutar.Minimum = new decimal(new int[] { 0, 0, 0, 0});
            this.numTutar.Size = new System.Drawing.Size(270, 25);
            this.numTutar.ThousandsSeparator = true;
            this.numTutar.Value = new decimal(new int[] { 0, 0, 0, 0});
            this.numTutar.Name = "numTutar";
            this.numTutar.TabIndex = 7;
            // 
            // cmbYontem
            // 
            this.cmbYontem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYontem.FormattingEnabled = true;
            this.cmbYontem.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı",
            "Havale/EFT"});
            this.cmbYontem.Location = new System.Drawing.Point(140, 140);
            this.cmbYontem.Size = new System.Drawing.Size(270, 25);
            this.cmbYontem.Name = "cmbYontem";
            this.cmbYontem.TabIndex = 8;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(140, 180);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Size = new System.Drawing.Size(270, 55);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAciklama.TabIndex = 9;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Location = new System.Drawing.Point(180, 262);
            this.btnKaydet.Size = new System.Drawing.Size(110, 38);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.TabIndex = 10;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnIptal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIptal.Location = new System.Drawing.Point(300, 262);
            this.btnIptal.Size = new System.Drawing.Size(110, 38);
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.TabIndex = 11;
            // 
            // FrmOdemeKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnKaydet;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(440, 320);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Ödeme";
            this.Controls.Add(this.lblUye);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblTutar);
            this.Controls.Add(this.lblYontem);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.cmbUye);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.numTutar);
            this.Controls.Add(this.cmbYontem);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmOdemeKayit";
            this.Load += new System.EventHandler(this.FrmOdemeKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUye;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Label lblYontem;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.ComboBox cmbUye;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.NumericUpDown numTutar;
        private System.Windows.Forms.ComboBox cmbYontem;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
