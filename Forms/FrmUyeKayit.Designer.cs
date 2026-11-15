namespace SporSalonuTakip
{
    partial class FrmUyeKayit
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
            this.grpKisisel = new System.Windows.Forms.GroupBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblDogum = new System.Windows.Forms.Label();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.dtpDogum = new System.Windows.Forms.DateTimePicker();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.grpUyelik = new System.Windows.Forms.GroupBox();
            this.lblPaket = new System.Windows.Forms.Label();
            this.lblAntrenor = new System.Windows.Forms.Label();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.lblBitisBaslik = new System.Windows.Forms.Label();
            this.cmbPaket = new System.Windows.Forms.ComboBox();
            this.cmbAntrenor = new System.Windows.Forms.ComboBox();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitisTarihi = new System.Windows.Forms.Label();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.lblOdemeBaslik = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.numTutar = new System.Windows.Forms.NumericUpDown();
            this.lblYontem = new System.Windows.Forms.Label();
            this.cmbYontem = new System.Windows.Forms.ComboBox();
            this.lblOdemeNot = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.grpKisisel.SuspendLayout();
            this.grpUyelik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).BeginInit();
            this.SuspendLayout();
            // 
            // grpKisisel
            // 
            this.grpKisisel.Location = new System.Drawing.Point(15, 10);
            this.grpKisisel.Size = new System.Drawing.Size(370, 350);
            this.grpKisisel.Text = "Kişisel Bilgiler";
            this.grpKisisel.Controls.Add(this.lblAd);
            this.grpKisisel.Controls.Add(this.lblSoyad);
            this.grpKisisel.Controls.Add(this.lblTelefon);
            this.grpKisisel.Controls.Add(this.lblEmail);
            this.grpKisisel.Controls.Add(this.lblDogum);
            this.grpKisisel.Controls.Add(this.lblCinsiyet);
            this.grpKisisel.Controls.Add(this.lblAdres);
            this.grpKisisel.Controls.Add(this.txtAd);
            this.grpKisisel.Controls.Add(this.txtSoyad);
            this.grpKisisel.Controls.Add(this.txtTelefon);
            this.grpKisisel.Controls.Add(this.txtEmail);
            this.grpKisisel.Controls.Add(this.dtpDogum);
            this.grpKisisel.Controls.Add(this.cmbCinsiyet);
            this.grpKisisel.Controls.Add(this.txtAdres);
            this.grpKisisel.Name = "grpKisisel";
            this.grpKisisel.TabIndex = 0;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(15, 33);
            this.lblAd.Text = "Ad:";
            this.lblAd.Name = "lblAd";
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAd.TabIndex = 1;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(15, 73);
            this.lblSoyad.Text = "Soyad:";
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSoyad.TabIndex = 2;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(15, 113);
            this.lblTelefon.Text = "Telefon:";
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTelefon.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(15, 153);
            this.lblEmail.Text = "E-posta:";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEmail.TabIndex = 4;
            // 
            // lblDogum
            // 
            this.lblDogum.AutoSize = true;
            this.lblDogum.Location = new System.Drawing.Point(15, 193);
            this.lblDogum.Text = "Doğum Tarihi:";
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDogum.TabIndex = 5;
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Location = new System.Drawing.Point(15, 233);
            this.lblCinsiyet.Text = "Cinsiyet:";
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCinsiyet.TabIndex = 6;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(15, 273);
            this.lblAdres.Text = "Adres:";
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAdres.TabIndex = 7;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(125, 30);
            this.txtAd.Size = new System.Drawing.Size(225, 25);
            this.txtAd.Name = "txtAd";
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.TabIndex = 8;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(125, 70);
            this.txtSoyad.Size = new System.Drawing.Size(225, 25);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.TabIndex = 9;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(125, 110);
            this.txtTelefon.Size = new System.Drawing.Size(225, 25);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.TabIndex = 10;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(125, 150);
            this.txtEmail.Size = new System.Drawing.Size(225, 25);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.TabIndex = 11;
            // 
            // dtpDogum
            // 
            this.dtpDogum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogum.Location = new System.Drawing.Point(125, 190);
            this.dtpDogum.Size = new System.Drawing.Size(225, 25);
            this.dtpDogum.Name = "dtpDogum";
            this.dtpDogum.TabIndex = 12;
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Items.AddRange(new object[] {
            "Erkek",
            "Kadın"});
            this.cmbCinsiyet.Location = new System.Drawing.Point(125, 230);
            this.cmbCinsiyet.Size = new System.Drawing.Size(225, 25);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.TabIndex = 13;
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(125, 270);
            this.txtAdres.Multiline = true;
            this.txtAdres.Size = new System.Drawing.Size(225, 60);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdres.TabIndex = 14;
            // 
            // grpUyelik
            // 
            this.grpUyelik.Location = new System.Drawing.Point(395, 10);
            this.grpUyelik.Size = new System.Drawing.Size(370, 350);
            this.grpUyelik.Text = "Üyelik ve Ödeme";
            this.grpUyelik.Controls.Add(this.lblPaket);
            this.grpUyelik.Controls.Add(this.lblAntrenor);
            this.grpUyelik.Controls.Add(this.lblBaslangic);
            this.grpUyelik.Controls.Add(this.lblBitisBaslik);
            this.grpUyelik.Controls.Add(this.cmbPaket);
            this.grpUyelik.Controls.Add(this.cmbAntrenor);
            this.grpUyelik.Controls.Add(this.dtpBaslangic);
            this.grpUyelik.Controls.Add(this.lblBitisTarihi);
            this.grpUyelik.Controls.Add(this.chkAktif);
            this.grpUyelik.Controls.Add(this.lblOdemeBaslik);
            this.grpUyelik.Controls.Add(this.lblTutar);
            this.grpUyelik.Controls.Add(this.numTutar);
            this.grpUyelik.Controls.Add(this.lblYontem);
            this.grpUyelik.Controls.Add(this.cmbYontem);
            this.grpUyelik.Controls.Add(this.lblOdemeNot);
            this.grpUyelik.Name = "grpUyelik";
            this.grpUyelik.TabIndex = 15;
            // 
            // lblPaket
            // 
            this.lblPaket.AutoSize = true;
            this.lblPaket.Location = new System.Drawing.Point(15, 33);
            this.lblPaket.Text = "Paket:";
            this.lblPaket.Name = "lblPaket";
            this.lblPaket.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPaket.TabIndex = 16;
            // 
            // lblAntrenor
            // 
            this.lblAntrenor.AutoSize = true;
            this.lblAntrenor.Location = new System.Drawing.Point(15, 73);
            this.lblAntrenor.Text = "Antrenör:";
            this.lblAntrenor.Name = "lblAntrenor";
            this.lblAntrenor.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAntrenor.TabIndex = 17;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(15, 113);
            this.lblBaslangic.Text = "Başlangıç:";
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBaslangic.TabIndex = 18;
            // 
            // lblBitisBaslik
            // 
            this.lblBitisBaslik.AutoSize = true;
            this.lblBitisBaslik.Location = new System.Drawing.Point(15, 153);
            this.lblBitisBaslik.Text = "Bitiş:";
            this.lblBitisBaslik.Name = "lblBitisBaslik";
            this.lblBitisBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBitisBaslik.TabIndex = 19;
            // 
            // cmbPaket
            // 
            this.cmbPaket.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaket.FormattingEnabled = true;
            this.cmbPaket.Location = new System.Drawing.Point(125, 30);
            this.cmbPaket.Size = new System.Drawing.Size(225, 25);
            this.cmbPaket.Name = "cmbPaket";
            this.cmbPaket.TabIndex = 20;
            this.cmbPaket.SelectedIndexChanged += new System.EventHandler(this.cmbPaket_SelectedIndexChanged);
            // 
            // cmbAntrenor
            // 
            this.cmbAntrenor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAntrenor.FormattingEnabled = true;
            this.cmbAntrenor.Location = new System.Drawing.Point(125, 70);
            this.cmbAntrenor.Size = new System.Drawing.Size(225, 25);
            this.cmbAntrenor.Name = "cmbAntrenor";
            this.cmbAntrenor.TabIndex = 21;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(125, 110);
            this.dtpBaslangic.Size = new System.Drawing.Size(225, 25);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.TabIndex = 22;
            this.dtpBaslangic.ValueChanged += new System.EventHandler(this.dtpBaslangic_ValueChanged);
            // 
            // lblBitisTarihi
            // 
            this.lblBitisTarihi.AutoSize = true;
            this.lblBitisTarihi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBitisTarihi.Location = new System.Drawing.Point(125, 153);
            this.lblBitisTarihi.Text = "-";
            this.lblBitisTarihi.Name = "lblBitisTarihi";
            this.lblBitisTarihi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBitisTarihi.TabIndex = 23;
            // 
            // chkAktif
            // 
            this.chkAktif.AutoSize = true;
            this.chkAktif.Location = new System.Drawing.Point(125, 188);
            this.chkAktif.Text = "Üyelik aktif";
            this.chkAktif.Name = "chkAktif";
            this.chkAktif.TabIndex = 24;
            // 
            // lblOdemeBaslik
            // 
            this.lblOdemeBaslik.AutoSize = true;
            this.lblOdemeBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOdemeBaslik.Location = new System.Drawing.Point(15, 222);
            this.lblOdemeBaslik.Text = "Ödeme";
            this.lblOdemeBaslik.Name = "lblOdemeBaslik";
            this.lblOdemeBaslik.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblOdemeBaslik.TabIndex = 25;
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(15, 253);
            this.lblTutar.Text = "Tutar (TL):";
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTutar.TabIndex = 26;
            // 
            // numTutar
            // 
            this.numTutar.DecimalPlaces = 2;
            this.numTutar.Location = new System.Drawing.Point(125, 250);
            this.numTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0});
            this.numTutar.Minimum = new decimal(new int[] { 0, 0, 0, 0});
            this.numTutar.Size = new System.Drawing.Size(225, 25);
            this.numTutar.ThousandsSeparator = true;
            this.numTutar.Value = new decimal(new int[] { 0, 0, 0, 0});
            this.numTutar.Name = "numTutar";
            this.numTutar.TabIndex = 27;
            // 
            // lblYontem
            // 
            this.lblYontem.AutoSize = true;
            this.lblYontem.Location = new System.Drawing.Point(15, 293);
            this.lblYontem.Text = "Yöntem:";
            this.lblYontem.Name = "lblYontem";
            this.lblYontem.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblYontem.TabIndex = 28;
            // 
            // cmbYontem
            // 
            this.cmbYontem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYontem.FormattingEnabled = true;
            this.cmbYontem.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı",
            "Havale/EFT"});
            this.cmbYontem.Location = new System.Drawing.Point(125, 290);
            this.cmbYontem.Size = new System.Drawing.Size(225, 25);
            this.cmbYontem.Name = "cmbYontem";
            this.cmbYontem.TabIndex = 29;
            // 
            // lblOdemeNot
            // 
            this.lblOdemeNot.AutoSize = true;
            this.lblOdemeNot.Location = new System.Drawing.Point(15, 322);
            this.lblOdemeNot.Text = "Düzenlemede tutar 0 bırakılırsa ödeme eklenmez.";
            this.lblOdemeNot.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOdemeNot.ForeColor = System.Drawing.Color.Gray;
            this.lblOdemeNot.Name = "lblOdemeNot";
            this.lblOdemeNot.TabIndex = 30;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(31, 84, 199);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Location = new System.Drawing.Point(535, 372);
            this.btnKaydet.Size = new System.Drawing.Size(110, 38);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.TabIndex = 31;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnIptal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIptal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIptal.Location = new System.Drawing.Point(655, 372);
            this.btnIptal.Size = new System.Drawing.Size(110, 38);
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.TabIndex = 32;
            // 
            // FrmUyeKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnKaydet;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(780, 425);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Üye";
            this.Controls.Add(this.grpKisisel);
            this.Controls.Add(this.grpUyelik);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmUyeKayit";
            this.Load += new System.EventHandler(this.FrmUyeKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTutar)).EndInit();
            this.grpUyelik.ResumeLayout(false);
            this.grpUyelik.PerformLayout();
            this.grpKisisel.ResumeLayout(false);
            this.grpKisisel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpKisisel;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblDogum;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker dtpDogum;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.GroupBox grpUyelik;
        private System.Windows.Forms.Label lblPaket;
        private System.Windows.Forms.Label lblAntrenor;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.Label lblBitisBaslik;
        private System.Windows.Forms.ComboBox cmbPaket;
        private System.Windows.Forms.ComboBox cmbAntrenor;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitisTarihi;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Label lblOdemeBaslik;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.NumericUpDown numTutar;
        private System.Windows.Forms.Label lblYontem;
        private System.Windows.Forms.ComboBox cmbYontem;
        private System.Windows.Forms.Label lblOdemeNot;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
