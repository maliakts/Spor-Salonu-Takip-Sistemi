namespace SporSalonuTakip
{
    partial class FrmPaketKayit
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
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblUcret = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.numSure = new System.Windows.Forms.NumericUpDown();
            this.numUcret = new System.Windows.Forms.NumericUpDown();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numSure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUcret)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 23);
            this.lblAd.Text = "Paket Adı:";
            this.lblAd.Name = "lblAd";
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAd.TabIndex = 0;
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(20, 63);
            this.lblSure.Text = "Süre (Ay):";
            this.lblSure.Name = "lblSure";
            this.lblSure.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSure.TabIndex = 1;
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Location = new System.Drawing.Point(20, 103);
            this.lblUcret.Text = "Ücret (TL):";
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUcret.TabIndex = 2;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 143);
            this.lblAciklama.Text = "Açıklama:";
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAciklama.TabIndex = 3;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(140, 20);
            this.txtAd.Size = new System.Drawing.Size(230, 25);
            this.txtAd.Name = "txtAd";
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.TabIndex = 4;
            // 
            // numSure
            // 
            this.numSure.Location = new System.Drawing.Point(140, 60);
            this.numSure.Maximum = new decimal(new int[] { 120, 0, 0, 0});
            this.numSure.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.numSure.Size = new System.Drawing.Size(230, 25);
            this.numSure.ThousandsSeparator = true;
            this.numSure.Value = new decimal(new int[] { 1, 0, 0, 0});
            this.numSure.Name = "numSure";
            this.numSure.TabIndex = 5;
            // 
            // numUcret
            // 
            this.numUcret.DecimalPlaces = 2;
            this.numUcret.Location = new System.Drawing.Point(140, 100);
            this.numUcret.Maximum = new decimal(new int[] { 1000000, 0, 0, 0});
            this.numUcret.Minimum = new decimal(new int[] { 0, 0, 0, 0});
            this.numUcret.Size = new System.Drawing.Size(230, 25);
            this.numUcret.ThousandsSeparator = true;
            this.numUcret.Value = new decimal(new int[] { 0, 0, 0, 0});
            this.numUcret.Name = "numUcret";
            this.numUcret.TabIndex = 6;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(140, 140);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Size = new System.Drawing.Size(230, 70);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAciklama.TabIndex = 7;
            // 
            // chkAktif
            // 
            this.chkAktif.AutoSize = true;
            this.chkAktif.Location = new System.Drawing.Point(140, 225);
            this.chkAktif.Text = "Paket aktif (satışta)";
            this.chkAktif.Name = "chkAktif";
            this.chkAktif.TabIndex = 8;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Location = new System.Drawing.Point(140, 270);
            this.btnKaydet.Size = new System.Drawing.Size(110, 38);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.TabIndex = 9;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnIptal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIptal.Location = new System.Drawing.Point(260, 270);
            this.btnIptal.Size = new System.Drawing.Size(110, 38);
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.TabIndex = 10;
            // 
            // FrmPaketKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnKaydet;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(400, 330);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Paket";
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblUcret);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.numSure);
            this.Controls.Add(this.numUcret);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.chkAktif);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmPaketKayit";
            this.Load += new System.EventHandler(this.FrmPaketKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numUcret)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSure)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.NumericUpDown numSure;
        private System.Windows.Forms.NumericUpDown numUcret;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
