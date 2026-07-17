namespace VeterinerKlinik.UI
{
    partial class FrmAnaEkran
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnHastalar;
        private System.Windows.Forms.Button btnSahipler;
        private System.Windows.Forms.Button btnRandevular;
        private System.Windows.Forms.Button btnAsilar;
        private System.Windows.Forms.Button btnTedaviler;
        private System.Windows.Forms.Button btnHizmetler;
        private System.Windows.Forms.Button btnOdemeler;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnKullanicilar;
        private System.Windows.Forms.Button btnLoglar;
        private System.Windows.Forms.Button btnCikis;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();

            // Sidebar menü butonları
            this.btnDashboard = CreateMenuButton("📊  Panel", 0);
            this.btnHastalar = CreateMenuButton("🐾  Hastalar", 1);
            this.btnSahipler = CreateMenuButton("👤  Sahipler", 2);
            this.btnRandevular = CreateMenuButton("📅  Randevular", 3);
            this.btnAsilar = CreateMenuButton("💉  Aşılar", 4);
            this.btnTedaviler = CreateMenuButton("💊  Tedaviler", 5);
            this.btnHizmetler = CreateMenuButton("🏥  Hizmetler", 6);
            this.btnOdemeler = CreateMenuButton("💰  Ödemeler", 7);
            this.btnRaporlar = CreateMenuButton("📈  Raporlar", 8);
            this.btnKullanicilar = CreateMenuButton("👥  Kullanıcılar", 9);
            this.btnLoglar = CreateMenuButton("📋  Loglar", 10);
            this.btnCikis = CreateMenuButton("🚪  Çıkış", 12);

            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(206, 248, 209);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(240, 700);

            // picLogo
            var picLogo = new System.Windows.Forms.PictureBox();
            picLogo.Size = new System.Drawing.Size(60, 60);
            picLogo.Location = new System.Drawing.Point(10, 8);
            picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picLogo.BackColor = System.Drawing.Color.Transparent;
            try { picLogo.Image = System.Drawing.Image.FromFile(System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "logo.png")); } catch { }

            // lblLogo
            this.lblLogo.AutoSize = false;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(28, 82, 40);
            this.lblLogo.Location = new System.Drawing.Point(70, 15);
            this.lblLogo.Size = new System.Drawing.Size(165, 50);
            this.lblLogo.Text = "Sempati KYS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlSidebar.Controls.Add(picLogo);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnHastalar);
            this.pnlSidebar.Controls.Add(this.btnSahipler);
            this.pnlSidebar.Controls.Add(this.btnRandevular);
            this.pnlSidebar.Controls.Add(this.btnAsilar);
            this.pnlSidebar.Controls.Add(this.btnTedaviler);
            this.pnlSidebar.Controls.Add(this.btnHizmetler);
            this.pnlSidebar.Controls.Add(this.btnOdemeler);
            this.pnlSidebar.Controls.Add(this.btnRaporlar);
            this.pnlSidebar.Controls.Add(this.btnKullanicilar);
            this.pnlSidebar.Controls.Add(this.btnLoglar);
            this.pnlSidebar.Controls.Add(this.btnCikis);

            // pnlUst - Üst bilgi çubuğu
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Size = new System.Drawing.Size(1040, 60);

            this.lblKullaniciBilgi.AutoSize = true;
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblKullaniciBilgi.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblKullaniciBilgi.Location = new System.Drawing.Point(20, 18);
            this.lblKullaniciBilgi.Text = "Hoş geldiniz";
            this.pnlUst.Controls.Add(this.lblKullaniciBilgi);

            // pnlIcerik - Ana içerik alanı
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(240, 243, 247);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(20);

            // FrmAnaEkran
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 750);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlSidebar);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sempati KYS - Veteriner Klinik Yönetim Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            try { this.Icon = new System.Drawing.Icon(System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "app.ico")); } catch { }

            this.ResumeLayout(false);
        }

        /// <summary>
        /// Sidebar için standart menü butonu oluşturur.
        /// </summary>
        private System.Windows.Forms.Button CreateMenuButton(string text, int index)
        {
            var btn = new System.Windows.Forms.Button();
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(170, 230, 180);
            btn.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            btn.ForeColor = System.Drawing.Color.FromArgb(40, 90, 50);
            btn.Location = new System.Drawing.Point(0, 80 + (index * 48));
            btn.Size = new System.Drawing.Size(240, 45);
            btn.Text = text;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            return btn;
        }
    }
}




