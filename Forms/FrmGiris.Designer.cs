namespace SporSalonuTakip
{
    partial class FrmGiris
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
            this.pnlSol = new System.Windows.Forms.Panel();
            this.lblSolIkon = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblOzellik1 = new System.Windows.Forms.Label();
            this.lblOzellik2 = new System.Windows.Forms.Label();
            this.lblOzellik3 = new System.Windows.Forms.Label();
            this.lblHos = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlSol.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSol.Controls.Add(this.lblOzellik3);
            this.pnlSol.Controls.Add(this.lblOzellik2);
            this.pnlSol.Controls.Add(this.lblOzellik1);
            this.pnlSol.Controls.Add(this.lblAltBaslik);
            this.pnlSol.Controls.Add(this.lblBaslik);
            this.pnlSol.Controls.Add(this.lblSolIkon);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(340, 480);
            this.pnlSol.TabIndex = 0;
            // 
            // lblSolIkon
            // 
            this.lblSolIkon.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblSolIkon.Font = new System.Drawing.Font("Segoe UI Emoji", 22F);
            this.lblSolIkon.ForeColor = System.Drawing.Color.White;
            this.lblSolIkon.Location = new System.Drawing.Point(40, 70);
            this.lblSolIkon.Name = "lblSolIkon";
            this.lblSolIkon.Size = new System.Drawing.Size(72, 72);
            this.lblSolIkon.TabIndex = 0;
            this.lblSolIkon.Text = "💪";
            this.lblSolIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(34, 160);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(240, 37);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "SPOR SALONU";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(74, 222, 128);
            this.lblAltBaslik.Location = new System.Drawing.Point(40, 200);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(130, 19);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Text = "TAKİP SİSTEMİ";
            // 
            // lblOzellik1
            // 
            this.lblOzellik1.AutoSize = true;
            this.lblOzellik1.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOzellik1.Location = new System.Drawing.Point(40, 290);
            this.lblOzellik1.Name = "lblOzellik1";
            this.lblOzellik1.Size = new System.Drawing.Size(200, 19);
            this.lblOzellik1.TabIndex = 3;
            this.lblOzellik1.Text = "✔   Üye ve paket takibi";
            // 
            // lblOzellik2
            // 
            this.lblOzellik2.AutoSize = true;
            this.lblOzellik2.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOzellik2.Location = new System.Drawing.Point(40, 326);
            this.lblOzellik2.Name = "lblOzellik2";
            this.lblOzellik2.Size = new System.Drawing.Size(200, 19);
            this.lblOzellik2.TabIndex = 4;
            this.lblOzellik2.Text = "✔   Ödeme ve gelir raporları";
            // 
            // lblOzellik3
            // 
            this.lblOzellik3.AutoSize = true;
            this.lblOzellik3.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOzellik3.Location = new System.Drawing.Point(40, 362);
            this.lblOzellik3.Name = "lblOzellik3";
            this.lblOzellik3.Size = new System.Drawing.Size(200, 19);
            this.lblOzellik3.TabIndex = 5;
            this.lblOzellik3.Text = "✔   Üye numarasıyla giriş - çıkış";
            // 
            // lblHos
            // 
            this.lblHos.AutoSize = true;
            this.lblHos.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHos.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHos.Location = new System.Drawing.Point(388, 80);
            this.lblHos.Name = "lblHos";
            this.lblHos.Size = new System.Drawing.Size(240, 37);
            this.lblHos.TabIndex = 6;
            this.lblHos.Text = "Hoş Geldiniz";
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAciklama.Location = new System.Drawing.Point(391, 122);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(210, 19);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Devam etmek için giriş yapın";
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKullanici.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKullanici.Location = new System.Drawing.Point(391, 180);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(90, 17);
            this.lblKullanici.TabIndex = 8;
            this.lblKullanici.Text = "Kullanıcı Adı";
            // 
            // txtKullanici
            // 
            this.txtKullanici.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKullanici.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKullanici.Location = new System.Drawing.Point(390, 202);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Size = new System.Drawing.Size(380, 27);
            this.txtKullanici.TabIndex = 1;
            this.txtKullanici.Text = "admin";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSifre.Location = new System.Drawing.Point(391, 248);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(36, 17);
            this.lblSifre.TabIndex = 9;
            this.lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.Location = new System.Drawing.Point(390, 270);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(380, 27);
            this.txtSifre.TabIndex = 2;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(390, 332);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(250, 46);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.White;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCikis.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnCikis.Location = new System.Drawing.Point(650, 332);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(120, 46);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // FrmGiris
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCikis;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblHos);
            this.Controls.Add(this.pnlSol);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş";
            this.Load += new System.EventHandler(this.FrmGiris_Load);
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Label lblSolIkon;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblOzellik1;
        private System.Windows.Forms.Label lblOzellik2;
        private System.Windows.Forms.Label lblOzellik3;
        private System.Windows.Forms.Label lblHos;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Button btnCikis;
    }
}
