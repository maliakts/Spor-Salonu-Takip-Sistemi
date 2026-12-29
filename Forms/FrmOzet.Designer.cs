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
            System.Windows.Forms.DataGridViewCellStyle dgvTakipBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTakipSatir = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTakipAlternatif = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHos = new System.Windows.Forms.Panel();
            this.lblHos = new System.Windows.Forms.Label();
            this.lblHosAlt = new System.Windows.Forms.Label();
            this.flpKartlar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlToplam = new System.Windows.Forms.Panel();
            this.lblToplamIkon = new System.Windows.Forms.Label();
            this.lblToplamBaslik = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblToplamAlt = new System.Windows.Forms.Label();
            this.pnlAktif = new System.Windows.Forms.Panel();
            this.lblAktifIkon = new System.Windows.Forms.Label();
            this.lblAktifBaslik = new System.Windows.Forms.Label();
            this.lblAktif = new System.Windows.Forms.Label();
            this.lblAktifAlt = new System.Windows.Forms.Label();
            this.pnlYakinda = new System.Windows.Forms.Panel();
            this.lblYakindaIkon = new System.Windows.Forms.Label();
            this.lblYakindaBaslik = new System.Windows.Forms.Label();
            this.lblYakinda = new System.Windows.Forms.Label();
            this.lblYakindaAlt = new System.Windows.Forms.Label();
            this.pnlDolmus = new System.Windows.Forms.Panel();
            this.lblDolmusIkon = new System.Windows.Forms.Label();
            this.lblDolmusBaslik = new System.Windows.Forms.Label();
            this.lblDolmus = new System.Windows.Forms.Label();
            this.lblDolmusAlt = new System.Windows.Forms.Label();
            this.pnlGelir = new System.Windows.Forms.Panel();
            this.lblGelirIkon = new System.Windows.Forms.Label();
            this.lblGelirBaslik = new System.Windows.Forms.Label();
            this.lblGelir = new System.Windows.Forms.Label();
            this.lblGelirAlt = new System.Windows.Forms.Label();
            this.pnlAntrenor = new System.Windows.Forms.Panel();
            this.lblAntrenorIkon = new System.Windows.Forms.Label();
            this.lblAntrenorBaslik = new System.Windows.Forms.Label();
            this.lblAntrenor = new System.Windows.Forms.Label();
            this.lblAntrenorAlt = new System.Windows.Forms.Label();
            this.pnlTablo = new System.Windows.Forms.Panel();
            this.dgvTakip = new System.Windows.Forms.DataGridView();
            this.pnlTabloBaslik = new System.Windows.Forms.Panel();
            this.lblListe = new System.Windows.Forms.Label();
            this.lblKayit = new System.Windows.Forms.Label();
            this.pnlHos.SuspendLayout();
            this.flpKartlar.SuspendLayout();
            this.pnlTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakip)).BeginInit();
            this.pnlTabloBaslik.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHos
            // 
            this.pnlHos.BackColor = System.Drawing.Color.Transparent;
            this.pnlHos.Controls.Add(this.lblHosAlt);
            this.pnlHos.Controls.Add(this.lblHos);
            this.pnlHos.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHos.Location = new System.Drawing.Point(0, 0);
            this.pnlHos.Name = "pnlHos";
            this.pnlHos.Size = new System.Drawing.Size(900, 76);
            this.pnlHos.TabIndex = 0;
            // 
            // lblHos
            // 
            this.lblHos.AutoSize = true;
            this.lblHos.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHos.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHos.Location = new System.Drawing.Point(-2, 0);
            this.lblHos.Name = "lblHos";
            this.lblHos.Size = new System.Drawing.Size(210, 32);
            this.lblHos.TabIndex = 0;
            this.lblHos.Text = "Hoş Geldiniz";
            // 
            // lblHosAlt
            // 
            this.lblHosAlt.AutoSize = true;
            this.lblHosAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHosAlt.Location = new System.Drawing.Point(1, 40);
            this.lblHosAlt.Name = "lblHosAlt";
            this.lblHosAlt.Size = new System.Drawing.Size(360, 17);
            this.lblHosAlt.TabIndex = 1;
            this.lblHosAlt.Text = "Spor Salonu Takip Sistemi  •  İşte bugünün özeti";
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
            this.flpKartlar.Location = new System.Drawing.Point(0, 76);
            this.flpKartlar.Name = "flpKartlar";
            this.flpKartlar.Size = new System.Drawing.Size(900, 140);
            this.flpKartlar.TabIndex = 1;
            // 
            // pnlToplam
            // 
            this.pnlToplam.BackColor = System.Drawing.Color.White;
            this.pnlToplam.Controls.Add(this.lblToplamAlt);
            this.pnlToplam.Controls.Add(this.lblToplam);
            this.pnlToplam.Controls.Add(this.lblToplamBaslik);
            this.pnlToplam.Controls.Add(this.lblToplamIkon);
            this.pnlToplam.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Size = new System.Drawing.Size(200, 126);
            this.pnlToplam.TabIndex = 3;
            // 
            // lblToplamIkon
            // 
            this.lblToplamIkon.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblToplamIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblToplamIkon.Location = new System.Drawing.Point(16, 16);
            this.lblToplamIkon.Name = "lblToplamIkon";
            this.lblToplamIkon.Size = new System.Drawing.Size(40, 40);
            this.lblToplamIkon.TabIndex = 0;
            this.lblToplamIkon.Text = "👥";
            this.lblToplamIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblToplamBaslik
            // 
            this.lblToplamBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToplamBaslik.AutoSize = false;
            this.lblToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblToplamBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblToplamBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblToplamBaslik.Name = "lblToplamBaslik";
            this.lblToplamBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblToplamBaslik.TabIndex = 1;
            this.lblToplamBaslik.Text = "TOPLAM ÜYE";
            this.lblToplamBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblToplam
            // 
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblToplam.Location = new System.Drawing.Point(14, 62);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(30, 30);
            this.lblToplam.TabIndex = 2;
            this.lblToplam.Text = "0";
            // 
            // lblToplamAlt
            // 
            this.lblToplamAlt.AutoSize = true;
            this.lblToplamAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblToplamAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblToplamAlt.Location = new System.Drawing.Point(17, 98);
            this.lblToplamAlt.Name = "lblToplamAlt";
            this.lblToplamAlt.Size = new System.Drawing.Size(80, 15);
            this.lblToplamAlt.TabIndex = 3;
            this.lblToplamAlt.Text = "Kayıtlı üye";
            // 
            // pnlAktif
            // 
            this.pnlAktif.BackColor = System.Drawing.Color.White;
            this.pnlAktif.Controls.Add(this.lblAktifAlt);
            this.pnlAktif.Controls.Add(this.lblAktif);
            this.pnlAktif.Controls.Add(this.lblAktifBaslik);
            this.pnlAktif.Controls.Add(this.lblAktifIkon);
            this.pnlAktif.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlAktif.Name = "pnlAktif";
            this.pnlAktif.Size = new System.Drawing.Size(200, 126);
            this.pnlAktif.TabIndex = 4;
            // 
            // lblAktifIkon
            // 
            this.lblAktifIkon.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblAktifIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblAktifIkon.Location = new System.Drawing.Point(16, 16);
            this.lblAktifIkon.Name = "lblAktifIkon";
            this.lblAktifIkon.Size = new System.Drawing.Size(40, 40);
            this.lblAktifIkon.TabIndex = 0;
            this.lblAktifIkon.Text = "✅";
            this.lblAktifIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAktifBaslik
            // 
            this.lblAktifBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAktifBaslik.AutoSize = false;
            this.lblAktifBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAktifBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAktifBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblAktifBaslik.Name = "lblAktifBaslik";
            this.lblAktifBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblAktifBaslik.TabIndex = 1;
            this.lblAktifBaslik.Text = "AKTİF ÜYE";
            this.lblAktifBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAktif
            // 
            this.lblAktif.AutoSize = true;
            this.lblAktif.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAktif.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAktif.Location = new System.Drawing.Point(14, 62);
            this.lblAktif.Name = "lblAktif";
            this.lblAktif.Size = new System.Drawing.Size(30, 30);
            this.lblAktif.TabIndex = 2;
            this.lblAktif.Text = "0";
            // 
            // lblAktifAlt
            // 
            this.lblAktifAlt.AutoSize = true;
            this.lblAktifAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAktifAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAktifAlt.Location = new System.Drawing.Point(17, 98);
            this.lblAktifAlt.Name = "lblAktifAlt";
            this.lblAktifAlt.Size = new System.Drawing.Size(80, 15);
            this.lblAktifAlt.TabIndex = 3;
            this.lblAktifAlt.Text = "Üyeliği devam eden";
            // 
            // pnlYakinda
            // 
            this.pnlYakinda.BackColor = System.Drawing.Color.White;
            this.pnlYakinda.Controls.Add(this.lblYakindaAlt);
            this.pnlYakinda.Controls.Add(this.lblYakinda);
            this.pnlYakinda.Controls.Add(this.lblYakindaBaslik);
            this.pnlYakinda.Controls.Add(this.lblYakindaIkon);
            this.pnlYakinda.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlYakinda.Name = "pnlYakinda";
            this.pnlYakinda.Size = new System.Drawing.Size(200, 126);
            this.pnlYakinda.TabIndex = 5;
            // 
            // lblYakindaIkon
            // 
            this.lblYakindaIkon.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblYakindaIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblYakindaIkon.Location = new System.Drawing.Point(16, 16);
            this.lblYakindaIkon.Name = "lblYakindaIkon";
            this.lblYakindaIkon.Size = new System.Drawing.Size(40, 40);
            this.lblYakindaIkon.TabIndex = 0;
            this.lblYakindaIkon.Text = "⏰";
            this.lblYakindaIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblYakindaBaslik
            // 
            this.lblYakindaBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYakindaBaslik.AutoSize = false;
            this.lblYakindaBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblYakindaBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblYakindaBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblYakindaBaslik.Name = "lblYakindaBaslik";
            this.lblYakindaBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblYakindaBaslik.TabIndex = 1;
            this.lblYakindaBaslik.Text = "YAKINDA BİTECEK";
            this.lblYakindaBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblYakinda
            // 
            this.lblYakinda.AutoSize = true;
            this.lblYakinda.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblYakinda.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblYakinda.Location = new System.Drawing.Point(14, 62);
            this.lblYakinda.Name = "lblYakinda";
            this.lblYakinda.Size = new System.Drawing.Size(30, 30);
            this.lblYakinda.TabIndex = 2;
            this.lblYakinda.Text = "0";
            // 
            // lblYakindaAlt
            // 
            this.lblYakindaAlt.AutoSize = true;
            this.lblYakindaAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblYakindaAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblYakindaAlt.Location = new System.Drawing.Point(17, 98);
            this.lblYakindaAlt.Name = "lblYakindaAlt";
            this.lblYakindaAlt.Size = new System.Drawing.Size(80, 15);
            this.lblYakindaAlt.TabIndex = 3;
            this.lblYakindaAlt.Text = "7 gün içinde bitecek";
            // 
            // pnlDolmus
            // 
            this.pnlDolmus.BackColor = System.Drawing.Color.White;
            this.pnlDolmus.Controls.Add(this.lblDolmusAlt);
            this.pnlDolmus.Controls.Add(this.lblDolmus);
            this.pnlDolmus.Controls.Add(this.lblDolmusBaslik);
            this.pnlDolmus.Controls.Add(this.lblDolmusIkon);
            this.pnlDolmus.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlDolmus.Name = "pnlDolmus";
            this.pnlDolmus.Size = new System.Drawing.Size(200, 126);
            this.pnlDolmus.TabIndex = 6;
            // 
            // lblDolmusIkon
            // 
            this.lblDolmusIkon.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.lblDolmusIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblDolmusIkon.Location = new System.Drawing.Point(16, 16);
            this.lblDolmusIkon.Name = "lblDolmusIkon";
            this.lblDolmusIkon.Size = new System.Drawing.Size(40, 40);
            this.lblDolmusIkon.TabIndex = 0;
            this.lblDolmusIkon.Text = "⛔";
            this.lblDolmusIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDolmusBaslik
            // 
            this.lblDolmusBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDolmusBaslik.AutoSize = false;
            this.lblDolmusBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDolmusBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDolmusBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblDolmusBaslik.Name = "lblDolmusBaslik";
            this.lblDolmusBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblDolmusBaslik.TabIndex = 1;
            this.lblDolmusBaslik.Text = "SÜRESİ DOLMUŞ";
            this.lblDolmusBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDolmus
            // 
            this.lblDolmus.AutoSize = true;
            this.lblDolmus.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDolmus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDolmus.Location = new System.Drawing.Point(14, 62);
            this.lblDolmus.Name = "lblDolmus";
            this.lblDolmus.Size = new System.Drawing.Size(30, 30);
            this.lblDolmus.TabIndex = 2;
            this.lblDolmus.Text = "0";
            // 
            // lblDolmusAlt
            // 
            this.lblDolmusAlt.AutoSize = true;
            this.lblDolmusAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDolmusAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDolmusAlt.Location = new System.Drawing.Point(17, 98);
            this.lblDolmusAlt.Name = "lblDolmusAlt";
            this.lblDolmusAlt.Size = new System.Drawing.Size(80, 15);
            this.lblDolmusAlt.TabIndex = 3;
            this.lblDolmusAlt.Text = "Yenileme bekliyor";
            // 
            // pnlGelir
            // 
            this.pnlGelir.BackColor = System.Drawing.Color.White;
            this.pnlGelir.Controls.Add(this.lblGelirAlt);
            this.pnlGelir.Controls.Add(this.lblGelir);
            this.pnlGelir.Controls.Add(this.lblGelirBaslik);
            this.pnlGelir.Controls.Add(this.lblGelirIkon);
            this.pnlGelir.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlGelir.Name = "pnlGelir";
            this.pnlGelir.Size = new System.Drawing.Size(200, 126);
            this.pnlGelir.TabIndex = 7;
            // 
            // lblGelirIkon
            // 
            this.lblGelirIkon.BackColor = System.Drawing.Color.FromArgb(237, 233, 254);
            this.lblGelirIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblGelirIkon.Location = new System.Drawing.Point(16, 16);
            this.lblGelirIkon.Name = "lblGelirIkon";
            this.lblGelirIkon.Size = new System.Drawing.Size(40, 40);
            this.lblGelirIkon.TabIndex = 0;
            this.lblGelirIkon.Text = "💰";
            this.lblGelirIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGelirBaslik
            // 
            this.lblGelirBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGelirBaslik.AutoSize = false;
            this.lblGelirBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGelirBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGelirBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblGelirBaslik.Name = "lblGelirBaslik";
            this.lblGelirBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblGelirBaslik.TabIndex = 1;
            this.lblGelirBaslik.Text = "BU AY GELİR";
            this.lblGelirBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGelir
            // 
            this.lblGelir.AutoSize = true;
            this.lblGelir.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGelir.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblGelir.Location = new System.Drawing.Point(14, 62);
            this.lblGelir.Name = "lblGelir";
            this.lblGelir.Size = new System.Drawing.Size(30, 30);
            this.lblGelir.TabIndex = 2;
            this.lblGelir.Text = "0,00 TL";
            // 
            // lblGelirAlt
            // 
            this.lblGelirAlt.AutoSize = true;
            this.lblGelirAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGelirAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGelirAlt.Location = new System.Drawing.Point(17, 98);
            this.lblGelirAlt.Name = "lblGelirAlt";
            this.lblGelirAlt.Size = new System.Drawing.Size(80, 15);
            this.lblGelirAlt.TabIndex = 3;
            this.lblGelirAlt.Text = "Tahsil edilen ödemeler";
            // 
            // pnlAntrenor
            // 
            this.pnlAntrenor.BackColor = System.Drawing.Color.White;
            this.pnlAntrenor.Controls.Add(this.lblAntrenorAlt);
            this.pnlAntrenor.Controls.Add(this.lblAntrenor);
            this.pnlAntrenor.Controls.Add(this.lblAntrenorBaslik);
            this.pnlAntrenor.Controls.Add(this.lblAntrenorIkon);
            this.pnlAntrenor.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlAntrenor.Name = "pnlAntrenor";
            this.pnlAntrenor.Size = new System.Drawing.Size(200, 126);
            this.pnlAntrenor.TabIndex = 8;
            // 
            // lblAntrenorIkon
            // 
            this.lblAntrenorIkon.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblAntrenorIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 13F);
            this.lblAntrenorIkon.Location = new System.Drawing.Point(16, 16);
            this.lblAntrenorIkon.Name = "lblAntrenorIkon";
            this.lblAntrenorIkon.Size = new System.Drawing.Size(40, 40);
            this.lblAntrenorIkon.TabIndex = 0;
            this.lblAntrenorIkon.Text = "🏋";
            this.lblAntrenorIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAntrenorBaslik
            // 
            this.lblAntrenorBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAntrenorBaslik.AutoSize = false;
            this.lblAntrenorBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAntrenorBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAntrenorBaslik.Location = new System.Drawing.Point(62, 16);
            this.lblAntrenorBaslik.Name = "lblAntrenorBaslik";
            this.lblAntrenorBaslik.Size = new System.Drawing.Size(130, 40);
            this.lblAntrenorBaslik.TabIndex = 1;
            this.lblAntrenorBaslik.Text = "AKTİF ANTRENÖR";
            this.lblAntrenorBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAntrenor
            // 
            this.lblAntrenor.AutoSize = true;
            this.lblAntrenor.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAntrenor.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAntrenor.Location = new System.Drawing.Point(14, 62);
            this.lblAntrenor.Name = "lblAntrenor";
            this.lblAntrenor.Size = new System.Drawing.Size(30, 30);
            this.lblAntrenor.TabIndex = 2;
            this.lblAntrenor.Text = "0";
            // 
            // lblAntrenorAlt
            // 
            this.lblAntrenorAlt.AutoSize = true;
            this.lblAntrenorAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAntrenorAlt.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAntrenorAlt.Location = new System.Drawing.Point(17, 98);
            this.lblAntrenorAlt.Name = "lblAntrenorAlt";
            this.lblAntrenorAlt.Size = new System.Drawing.Size(80, 15);
            this.lblAntrenorAlt.TabIndex = 3;
            this.lblAntrenorAlt.Text = "Çalışan antrenör";
            // 
            // pnlTablo
            // 
            this.pnlTablo.BackColor = System.Drawing.Color.White;
            this.pnlTablo.Controls.Add(this.dgvTakip);
            this.pnlTablo.Controls.Add(this.pnlTabloBaslik);
            this.pnlTablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTablo.Location = new System.Drawing.Point(0, 216);
            this.pnlTablo.Name = "pnlTablo";
            this.pnlTablo.Size = new System.Drawing.Size(900, 384);
            this.pnlTablo.TabIndex = 2;
            // 
            // pnlTabloBaslik
            // 
            this.pnlTabloBaslik.BackColor = System.Drawing.Color.White;
            this.pnlTabloBaslik.Controls.Add(this.lblKayit);
            this.pnlTabloBaslik.Controls.Add(this.lblListe);
            this.pnlTabloBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabloBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlTabloBaslik.Name = "pnlTabloBaslik";
            this.pnlTabloBaslik.Size = new System.Drawing.Size(900, 56);
            this.pnlTabloBaslik.TabIndex = 1;
            // 
            // lblListe
            // 
            this.lblListe.AutoSize = true;
            this.lblListe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListe.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblListe.Location = new System.Drawing.Point(20, 16);
            this.lblListe.Name = "lblListe";
            this.lblListe.Size = new System.Drawing.Size(420, 25);
            this.lblListe.TabIndex = 0;
            this.lblListe.Text = "Takip edilmesi gereken üyeler (7 gün içinde bitecek veya süresi dolmuş)";
            // 
            // lblKayit
            // 
            this.lblKayit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayit.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKayit.Location = new System.Drawing.Point(760, 17);
            this.lblKayit.Name = "lblKayit";
            this.lblKayit.Size = new System.Drawing.Size(120, 22);
            this.lblKayit.TabIndex = 1;
            this.lblKayit.Text = "0 kayıt";
            this.lblKayit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvTakip
            // 
            dgvTakipBaslik.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            dgvTakipBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dgvTakipBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dgvTakipBaslik.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvTakipBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            dgvTakipSatir.BackColor = System.Drawing.Color.White;
            dgvTakipSatir.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dgvTakipSatir.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dgvTakipSatir.SelectionBackColor = System.Drawing.Color.FromArgb(220, 252, 231);
            dgvTakipSatir.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dgvTakipAlternatif.BackColor = System.Drawing.Color.White;
            this.dgvTakip.AllowUserToAddRows = false;
            this.dgvTakip.AllowUserToDeleteRows = false;
            this.dgvTakip.AllowUserToResizeRows = false;
            this.dgvTakip.AlternatingRowsDefaultCellStyle = dgvTakipAlternatif;
            this.dgvTakip.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTakip.BackgroundColor = System.Drawing.Color.White;
            this.dgvTakip.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTakip.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTakip.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTakip.ColumnHeadersDefaultCellStyle = dgvTakipBaslik;
            this.dgvTakip.ColumnHeadersHeight = 44;
            this.dgvTakip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTakip.DefaultCellStyle = dgvTakipSatir;
            this.dgvTakip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTakip.EnableHeadersVisualStyles = false;
            this.dgvTakip.GridColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvTakip.Location = new System.Drawing.Point(0, 56);
            this.dgvTakip.MultiSelect = false;
            this.dgvTakip.Name = "dgvTakip";
            this.dgvTakip.ReadOnly = true;
            this.dgvTakip.RowHeadersVisible = false;
            this.dgvTakip.RowTemplate.Height = 46;
            this.dgvTakip.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTakip.Size = new System.Drawing.Size(900, 328);
            this.dgvTakip.TabIndex = 0;
            // 
            // FrmOzet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.pnlTablo);
            this.Controls.Add(this.flpKartlar);
            this.Controls.Add(this.pnlHos);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmOzet";
            this.Text = "Genel Özet";
            this.Load += new System.EventHandler(this.FrmOzet_Load);
            this.pnlHos.ResumeLayout(false);
            this.pnlHos.PerformLayout();
            this.flpKartlar.ResumeLayout(false);
            this.flpKartlar.PerformLayout();
            this.pnlTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakip)).EndInit();
            this.pnlTabloBaslik.ResumeLayout(false);
            this.pnlTabloBaslik.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHos;
        private System.Windows.Forms.Label lblHos;
        private System.Windows.Forms.Label lblHosAlt;
        private System.Windows.Forms.FlowLayoutPanel flpKartlar;
        private System.Windows.Forms.Panel pnlToplam;
        private System.Windows.Forms.Label lblToplamIkon;
        private System.Windows.Forms.Label lblToplamBaslik;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblToplamAlt;
        private System.Windows.Forms.Panel pnlAktif;
        private System.Windows.Forms.Label lblAktifIkon;
        private System.Windows.Forms.Label lblAktifBaslik;
        private System.Windows.Forms.Label lblAktif;
        private System.Windows.Forms.Label lblAktifAlt;
        private System.Windows.Forms.Panel pnlYakinda;
        private System.Windows.Forms.Label lblYakindaIkon;
        private System.Windows.Forms.Label lblYakindaBaslik;
        private System.Windows.Forms.Label lblYakinda;
        private System.Windows.Forms.Label lblYakindaAlt;
        private System.Windows.Forms.Panel pnlDolmus;
        private System.Windows.Forms.Label lblDolmusIkon;
        private System.Windows.Forms.Label lblDolmusBaslik;
        private System.Windows.Forms.Label lblDolmus;
        private System.Windows.Forms.Label lblDolmusAlt;
        private System.Windows.Forms.Panel pnlGelir;
        private System.Windows.Forms.Label lblGelirIkon;
        private System.Windows.Forms.Label lblGelirBaslik;
        private System.Windows.Forms.Label lblGelir;
        private System.Windows.Forms.Label lblGelirAlt;
        private System.Windows.Forms.Panel pnlAntrenor;
        private System.Windows.Forms.Label lblAntrenorIkon;
        private System.Windows.Forms.Label lblAntrenorBaslik;
        private System.Windows.Forms.Label lblAntrenor;
        private System.Windows.Forms.Label lblAntrenorAlt;
        private System.Windows.Forms.Panel pnlTablo;
        private System.Windows.Forms.DataGridView dgvTakip;
        private System.Windows.Forms.Panel pnlTabloBaslik;
        private System.Windows.Forms.Label lblListe;
        private System.Windows.Forms.Label lblKayit;
    }
}
