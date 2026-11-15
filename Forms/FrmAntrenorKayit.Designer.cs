namespace SporSalonuTakip
{
    partial class FrmAntrenorKayit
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
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblUzmanlik = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtUzmanlik = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 23);
            this.lblAd.Text = "Ad:";
            this.lblAd.Name = "lblAd";
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAd.TabIndex = 0;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(20, 63);
            this.lblSoyad.Text = "Soyad:";
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSoyad.TabIndex = 1;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(20, 103);
            this.lblTelefon.Text = "Telefon:";
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTelefon.TabIndex = 2;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 143);
            this.lblEmail.Text = "E-posta:";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEmail.TabIndex = 3;
            // 
            // lblUzmanlik
            // 
            this.lblUzmanlik.AutoSize = true;
            this.lblUzmanlik.Location = new System.Drawing.Point(20, 183);
            this.lblUzmanlik.Text = "Uzmanlık:";
            this.lblUzmanlik.Name = "lblUzmanlik";
            this.lblUzmanlik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUzmanlik.TabIndex = 4;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 223);
            this.lblAciklama.Text = "Açıklama:";
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAciklama.TabIndex = 5;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(140, 20);
            this.txtAd.Size = new System.Drawing.Size(230, 25);
            this.txtAd.Name = "txtAd";
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.TabIndex = 6;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(140, 60);
            this.txtSoyad.Size = new System.Drawing.Size(230, 25);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.TabIndex = 7;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(140, 100);
            this.txtTelefon.Size = new System.Drawing.Size(230, 25);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.TabIndex = 8;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(140, 140);
            this.txtEmail.Size = new System.Drawing.Size(230, 25);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.TabIndex = 9;
            // 
            // txtUzmanlik
            // 
            this.txtUzmanlik.Location = new System.Drawing.Point(140, 180);
            this.txtUzmanlik.Size = new System.Drawing.Size(230, 25);
            this.txtUzmanlik.Name = "txtUzmanlik";
            this.txtUzmanlik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUzmanlik.TabIndex = 10;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(140, 220);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Size = new System.Drawing.Size(230, 60);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAciklama.TabIndex = 11;
            // 
            // chkAktif
            // 
            this.chkAktif.AutoSize = true;
            this.chkAktif.Location = new System.Drawing.Point(140, 292);
            this.chkAktif.Text = "Antrenör aktif";
            this.chkAktif.Name = "chkAktif";
            this.chkAktif.TabIndex = 12;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Location = new System.Drawing.Point(140, 335);
            this.btnKaydet.Size = new System.Drawing.Size(110, 38);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.TabIndex = 13;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnIptal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIptal.Location = new System.Drawing.Point(260, 335);
            this.btnIptal.Size = new System.Drawing.Size(110, 38);
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.TabIndex = 14;
            // 
            // FrmAntrenorKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnKaydet;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(420, 395);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Antrenör";
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblUzmanlik);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtUzmanlik);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.chkAktif);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmAntrenorKayit";
            this.Load += new System.EventHandler(this.FrmAntrenorKayit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblUzmanlik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtUzmanlik;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
