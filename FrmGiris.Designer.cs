namespace VeterinerKlinik.UI
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblHata;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSol = new System.Windows.Forms.Panel();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblHata = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();

            // pnlSol - Koyu arka plan paneli
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(206, 248, 209);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Size = new System.Drawing.Size(380, 500);
            this.pnlSol.Controls.Add(this.picLogo);
            this.pnlSol.Controls.Add(this.lblBaslik);
            this.pnlSol.Controls.Add(this.lblAltBaslik);
            this.pnlSol.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Frm_MouseDown);

            // picLogo
            this.picLogo.Location = new System.Drawing.Point(140, 80);
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            try { this.picLogo.Image = System.Drawing.Image.FromFile(System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "logo.png")); } catch { }

            // lblBaslik
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(28, 82, 40);
            this.lblBaslik.Location = new System.Drawing.Point(20, 200);
            this.lblBaslik.Size = new System.Drawing.Size(340, 50);
            this.lblBaslik.Text = "Sempati KYS";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblAltBaslik
            this.lblAltBaslik.AutoSize = false;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(46, 125, 60);
            this.lblAltBaslik.Location = new System.Drawing.Point(20, 260);
            this.lblAltBaslik.Size = new System.Drawing.Size(340, 60);
            this.lblAltBaslik.Text = "Veteriner Klinik\r\nYönetim Sistemi";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlSag - Giriş formu paneli
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Controls.Add(this.btnKapat);
            this.pnlSag.Controls.Add(this.lblKullaniciAdi);
            this.pnlSag.Controls.Add(this.txtKullaniciAdi);
            this.pnlSag.Controls.Add(this.lblSifre);
            this.pnlSag.Controls.Add(this.txtSifre);
            this.pnlSag.Controls.Add(this.btnGiris);
            this.pnlSag.Controls.Add(this.lblHata);
            this.pnlSag.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Frm_MouseDown);

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnKapat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(200, 35, 51);
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.Gray;
            this.btnKapat.Location = new System.Drawing.Point(360, 0);
            this.btnKapat.Size = new System.Drawing.Size(40, 40);
            this.btnKapat.Text = "X";
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            // lblKullaniciAdi
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblKullaniciAdi.Location = new System.Drawing.Point(60, 140);
            this.lblKullaniciAdi.Text = "Kullanıcı Adı";

            // txtKullaniciAdi
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(60, 170);
            this.txtKullaniciAdi.Size = new System.Drawing.Size(280, 34);
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblSifre
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblSifre.Location = new System.Drawing.Point(60, 230);
            this.lblSifre.Text = "Şifre";

            // txtSifre
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Location = new System.Drawing.Point(60, 260);
            this.txtSifre.Size = new System.Drawing.Size(280, 34);
            this.txtSifre.UseSystemPasswordChar = true;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // btnGiris
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(206, 248, 209);
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.FromArgb(28, 82, 40);
            this.btnGiris.Location = new System.Drawing.Point(60, 330);
            this.btnGiris.Size = new System.Drawing.Size(280, 48);
            this.btnGiris.Text = "GİRİŞ YAP";
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // lblHata
            this.lblHata.AutoSize = false;
            this.lblHata.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHata.ForeColor = System.Drawing.Color.Red;
            this.lblHata.Location = new System.Drawing.Point(60, 390);
            this.lblHata.Size = new System.Drawing.Size(280, 40);
            this.lblHata.Text = "";
            this.lblHata.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // FrmGiris
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sempati KYS - Giriş";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Frm_MouseDown);
            try { this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "app.ico")); } catch { }
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}




