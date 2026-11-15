namespace SporSalonuTakip
{
    partial class FrmYuzTanima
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
            this.components = new System.ComponentModel.Container();
            this.pbKamera = new System.Windows.Forms.PictureBox();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbKamera)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            //
            // pbKamera
            //
            this.pbKamera.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pbKamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbKamera.Location = new System.Drawing.Point(0, 0);
            this.pbKamera.Name = "pbKamera";
            this.pbKamera.Size = new System.Drawing.Size(684, 491);
            this.pbKamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbKamera.TabIndex = 0;
            this.pbKamera.TabStop = false;
            //
            // pnlAlt
            //
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Controls.Add(this.lblBilgi);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 491);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(684, 70);
            this.pnlAlt.TabIndex = 1;
            //
            // lblBilgi
            //
            this.lblBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(684, 70);
            this.lblBilgi.TabIndex = 0;
            this.lblBilgi.Text = "Kamera açılıyor...";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // timer1
            //
            this.timer1.Interval = 200;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // FrmYuzTanima
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(684, 561);
            this.Controls.Add(this.pbKamera);
            this.Controls.Add(this.pnlAlt);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimizeBox = false;
            this.Name = "FrmYuzTanima";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yüz ile Giriş";
            this.Load += new System.EventHandler(this.FrmYuzTanima_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbKamera)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pbKamera;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Timer timer1;
    }
}
