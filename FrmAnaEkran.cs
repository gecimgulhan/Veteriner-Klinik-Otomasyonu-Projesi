using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.DataAccess;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Ana ekran - Dashboard ve sol menü yönetimi.
    /// Rol tabanlı menü görünürlüğü bu formda kontrol edilir.
    /// </summary>
    public partial class FrmAnaEkran : Form
    {
        private readonly RandevuBLL _randevuBll = new();
        private readonly HatirlatmaBLL _hatirlatmaBll = new();
        private readonly RaporDAL _raporDal = new();

        public FrmAnaEkran()
        {
            InitializeComponent();
            UIHelper.ArkaPlanUygula(this);
            this.Load += FrmAnaEkran_Load;
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void FrmAnaEkran_Load(object? sender, EventArgs e)
        {
            // Kullanıcı bilgisini üst çubuğa yaz
            if (Oturum.AktifKullanici != null)
            {
                lblKullaniciBilgi.Text = $"👤 {Oturum.AktifKullanici.TamAd}  |  Rol: {Oturum.AktifKullanici.Rol}  |  📅 {DateTime.Now:dd.MM.yyyy}";
            }

            // Rol bazlı menü erişim kontrolü
            RolKontrolu();

            // Menü tıklama olaylarını bağla
            btnDashboard.Click += (s, ev) => DashboardYukle();
            btnHastalar.Click += (s, ev) => IcerikFormAc(new FrmHayvanlar());
            btnSahipler.Click += (s, ev) => IcerikFormAc(new FrmSahipler());
            btnRandevular.Click += (s, ev) => IcerikFormAc(new FrmRandevular());
            btnAsilar.Click += (s, ev) => IcerikFormAc(new FrmAsilar());
            btnTedaviler.Click += (s, ev) => IcerikFormAc(new FrmTedaviler());
            btnHizmetler.Click += (s, ev) => IcerikFormAc(new FrmHizmetler());
            btnOdemeler.Click += (s, ev) => IcerikFormAc(new FrmOdemeler());
            btnRaporlar.Click += (s, ev) => IcerikFormAc(new FrmRaporlar());
            btnKullanicilar.Click += (s, ev) => IcerikFormAc(new FrmKullanicilar());
            btnLoglar.Click += (s, ev) => IcerikFormAc(new FrmLoglar());
            btnCikis.Click += (s, ev) => CikisYap();

            // Dashboard'u başlangıçta yükle
            DashboardYukle();
        }

        /// <summary>
        /// Kullanıcı rolüne göre menü butonlarının görünürlüğünü ayarlar.
        /// </summary>
        private void RolKontrolu()
        {
            // Yönetici her şeyi görebilir
            if (!Oturum.YoneticiMi)
            {
                // Veteriner - Kullanıcı yönetimi göremez, logları görebilir
                if (Oturum.VeterinerMi)
                {
                    btnKullanicilar.Visible = false;
                }

                // Hayvan Sahibi - Sadece sınırlı menü, kişiselleştirilmiş etiketler
                if (Oturum.HayvanSahibiMi)
                {
                    btnKullanicilar.Visible = false;
                    btnLoglar.Visible = false;
                    btnHizmetler.Visible = false;
                    btnRaporlar.Visible = false;
                    btnSahipler.Visible = false;
                    btnTedaviler.Visible = false;

                    // Menü etiketlerini sahip dostu yap
                    btnDashboard.Text = "🏠  Panelim";
                    btnHastalar.Text = "🐾  Hayvanlarım";
                    btnRandevular.Text = "📅  Randevularım";
                    btnAsilar.Text = "💉  Aşı Takibi";
                    btnOdemeler.Text = "💰  Ödeme Takibi";
                }
            }

            // Sol menüdeki boşlukları (düzensizliği) gidermek için görünür butonları yeniden sırala
            int yPos = 80;
            Button[] menuButonlari = { 
                btnDashboard, btnHastalar, btnSahipler, btnRandevular, 
                btnAsilar, btnTedaviler, btnHizmetler, btnOdemeler, 
                btnRaporlar, btnKullanicilar, btnLoglar 
            };

            foreach (var btn in menuButonlari)
            {
                if (btn.Visible)
                {
                    btn.Location = new Point(0, yPos);
                    yPos += 48;
                }
            }

            // Çıkış butonunu her zaman menünün en altına uygun bir boşlukla yerleştir
            btnCikis.Location = new Point(0, yPos + 48);
        }

        /// <summary>
        /// Dashboard'u orta panele yükler: bugünün randevuları ve acil hatırlatmalar.
        /// </summary>
        private void DashboardYukle()
        {
            pnlIcerik.Controls.Clear();

            try
            {
                if (Oturum.HayvanSahibiMi)
                {
                    if (Oturum.SahipID > 0)
                    {
                        SahipDashboardYukle();
                    }
                    else
                    {
                        pnlIcerik.Controls.Add(new Label { Text = "Sistemde e-posta adresinizle eşleşen bir 'Hayvan Sahibi' profili bulunamadı.\nLütfen kliniğimizle iletişime geçin.", Font = new Font("Segoe UI", 12F), ForeColor = Color.FromArgb(192, 57, 43), Location = new Point(20, 20), AutoSize = true });
                    }
                    return;
                }

                // ---- Yönetici/Veteriner İstatistik Kartları ----
                DataTable stats = _raporDal.ToplamIstatistikler();
                if (stats.Rows.Count > 0)
                {
                    var row = stats.Rows[0];
                    KartOlustur("🐾 Toplam Hayvan", row["ToplamHayvan"].ToString()!, Color.FromArgb(52, 152, 219), 20);
                    KartOlustur("👤 Toplam Sahip", row["ToplamSahip"].ToString()!, Color.FromArgb(46, 204, 113), 230);
                    KartOlustur("📅 Bugünkü Randevu", row["BugunkuRandevu"].ToString()!, Color.FromArgb(155, 89, 182), 440);
                    KartOlustur("💰 Bekleyen Ödeme", Convert.ToDecimal(row["BekleyenOdeme"]).ToString("C")!, Color.FromArgb(231, 76, 60), 650);
                }

                // ---- Bugünün Randevuları ----
                pnlIcerik.Controls.Add(new Label { Text = "📅 Bugünün Randevuları", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(20, 170), AutoSize = true });
                var dgvRandevular = StilliDgv(new Point(20, 210), new Size(580, 300));
                dgvRandevular.DataSource = _randevuBll.BugununRandevulari();
                pnlIcerik.Controls.Add(dgvRandevular);

                // ---- Acil Hatırlatmalar ----
                pnlIcerik.Controls.Add(new Label { Text = "⚠️ Acil Hatırlatmalar", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(192, 57, 43), Location = new Point(630, 170), AutoSize = true });
                var hatirlatmalar = _hatirlatmaBll.AcilHatirlatmalar();
                int y = 210;
                foreach (var h in hatirlatmalar)
                {
                    var kart = new Panel { Location = new Point(630, y), Size = new Size(350, 60), BackColor = Color.FromArgb(255, 243, 224), Padding = new Padding(10) };
                    kart.Controls.Add(new Label { Text = $"🔔 {h.HayvanAdi}: {h.Mesaj}", Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(60, 60, 60), AutoSize = false, Size = new Size(330, 40), Location = new Point(10, 10) });
                    pnlIcerik.Controls.Add(kart);
                    y += 70;
                    if (y > 500) break;
                }
                if (hatirlatmalar.Count == 0)
                    pnlIcerik.Controls.Add(new Label { Text = "✅ Acil hatırlatma bulunmuyor.", Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(46, 204, 113), Location = new Point(630, 210), AutoSize = true });
            }
            catch (Exception ex)
            {
                pnlIcerik.Controls.Add(new Label { Text = $"Dashboard yüklenirken hata: {ex.Message}", Font = new Font("Segoe UI", 10F), ForeColor = Color.Red, Location = new Point(20, 20), AutoSize = true });
            }
        }

        /// <summary>
        /// Hayvan Sahibi için kişiselleştirilmiş dashboard:
        /// Karşılama, istatistik kartları, hayvanlarım kartları, yaklaşan aşılar, randevu takibi.
        /// </summary>
        private void SahipDashboardYukle()
        {
            var _hayvanBll = new HayvanBLL();
            var _asiBll = new AsiBLL();
            int sahipId = Oturum.SahipID;

            // Scrollable panel
            var scroll = new Panel { AutoScroll = true, Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 243, 247) };
            pnlIcerik.Controls.Add(scroll);

            int cy = 10; // current Y

            // ---- Karşılama Mesajı ----
            string ad = Oturum.AktifKullanici?.Ad ?? "Kullanıcı";
            scroll.Controls.Add(new Label
            {
                Text = $"👋 Hoş geldiniz, {ad}!",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 42, 86),
                Location = new Point(20, cy),
                AutoSize = true
            });
            cy += 50;
            scroll.Controls.Add(new Label
            {
                Text = $"📅 {DateTime.Now:dd MMMM yyyy, dddd}  •  Panelin özeti aşağıda.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(120, 120, 120),
                Location = new Point(20, cy),
                AutoSize = true
            });
            cy += 40;

            // ---- İstatistik Kartları ----
            DataTable stats = _raporDal.SahipIstatistikleri(sahipId);
            if (stats.Rows.Count > 0)
            {
                var row = stats.Rows[0];
                KartOlusturAt(scroll, "🐾 Kayıtlı Hayvanlarım", row["ToplamHayvan"].ToString()!, Color.FromArgb(52, 152, 219), 20, cy);
                KartOlusturAt(scroll, "📅 Aktif Randevularım", row["YaklasanRandevu"].ToString()!, Color.FromArgb(155, 89, 182), 230, cy);
                KartOlusturAt(scroll, "💉 Yaklaşan Aşı", row["YaklasanAsi"].ToString()!, Color.FromArgb(230, 126, 34), 440, cy);
                KartOlusturAt(scroll, "💳 Toplam Harcamam", Convert.ToDecimal(row["ToplamHarcama"]).ToString("C")!, Color.FromArgb(39, 174, 96), 650, cy);
            }
            cy += 140;

            // ---- Hayvanlarım (Kart Yapısı) ----
            scroll.Controls.Add(new Label { Text = "🐾 Hayvanlarım", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, cy), AutoSize = true });
            cy += 40;

            var hayvanlar = _hayvanBll.SahipHayvanlariniListele(sahipId);
            int hx = 20;
            foreach (var h in hayvanlar)
            {
                var kart = new Panel { Location = new Point(hx, cy), Size = new Size(195, 140), BackColor = Color.White };
                kart.Paint += (s, e) => { using var pen = new Pen(Color.FromArgb(220, 225, 230), 1); e.Graphics.DrawRectangle(pen, 0, 0, kart.Width - 1, kart.Height - 1); };

                string turEmoji = h.Tur.ToLower() switch { "kedi" => "🐱", "köpek" => "🐶", "kuş" => "🐦", "hamster" => "🐹", "tavşan" => "🐰", "balık" => "🐠", _ => "🐾" };
                kart.Controls.Add(new Label { Text = turEmoji, Font = new Font("Segoe UI", 24F), Location = new Point(10, 8), AutoSize = true });
                kart.Controls.Add(new Label { Text = h.HayvanAdi, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(10, 60), AutoSize = true });
                kart.Controls.Add(new Label { Text = $"{h.Tur} • {h.Irk}", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.Gray, Location = new Point(10, 85), AutoSize = true });
                kart.Controls.Add(new Label { Text = $"{h.Cinsiyet} • {h.Yas} yaş • {h.Kilo:0.#} kg", Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(10, 108), AutoSize = true });

                scroll.Controls.Add(kart);
                hx += 210;
                if (hx > 850) { hx = 20; cy += 155; }
            }
            if (hayvanlar.Count == 0)
            {
                scroll.Controls.Add(new Label { Text = "Henüz kayıtlı hayvanınız bulunmuyor.", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, Location = new Point(20, cy), AutoSize = true });
            }
            cy += 160;

            // ---- Yaklaşan Aşılar ----
            scroll.Controls.Add(new Label { Text = "💉 Yaklaşan Aşılar", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(230, 126, 34), Location = new Point(20, cy), AutoSize = true });
            cy += 40;

            var yaklasanAsilar = _asiBll.SahipleGoreYaklasanAsilar(sahipId);
            if (yaklasanAsilar.Count > 0)
            {
                foreach (var a in yaklasanAsilar)
                {
                    int kalanGun = (a.SonrakiAsiTarihi!.Value.Date - DateTime.Today).Days;
                    Color kartRenk = kalanGun <= 3 ? Color.FromArgb(255, 235, 235) : kalanGun <= 7 ? Color.FromArgb(255, 248, 230) : Color.FromArgb(235, 248, 255);
                    string acillik = kalanGun == 0 ? "⚠️ BUGÜN!" : kalanGun <= 3 ? $"⚠️ {kalanGun} gün kaldı" : $"📅 {kalanGun} gün kaldı";

                    var kart = new Panel { Location = new Point(20, cy), Size = new Size(830, 50), BackColor = kartRenk };
                    kart.Controls.Add(new Label { Text = $"💉 {a.HayvanAdi} — {a.AsiAdi}", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(10, 5), AutoSize = true });
                    kart.Controls.Add(new Label { Text = $"{a.SonrakiAsiTarihi:dd.MM.yyyy}  •  {acillik}", Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(10, 27), AutoSize = true });
                    scroll.Controls.Add(kart);
                    cy += 58;
                    if (cy > 2000) break;
                }
            }
            else
            {
                scroll.Controls.Add(new Label { Text = "✅ Yaklaşan aşı bulunmuyor.", Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(46, 204, 113), Location = new Point(20, cy), AutoSize = true });
                cy += 30;
            }
            cy += 20;

            // ---- Randevu Takibi ----
            scroll.Controls.Add(new Label { Text = "📅 Randevu Takibi", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(155, 89, 182), Location = new Point(20, cy), AutoSize = true });
            cy += 40;

            var dgvRandevu = StilliDgv(new Point(20, cy), new Size(830, 250));
            dgvRandevu.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            var randevular = _randevuBll.SahipleGoreListele(sahipId);
            dgvRandevu.DataSource = randevular;
            dgvRandevu.DataBindingComplete += (s, e) =>
            {
                if (dgvRandevu.Columns.Contains("RandevuID")) dgvRandevu.Columns["RandevuID"].Visible = false;
                if (dgvRandevu.Columns.Contains("HayvanID")) dgvRandevu.Columns["HayvanID"].Visible = false;
                if (dgvRandevu.Columns.Contains("VeterinerID")) dgvRandevu.Columns["VeterinerID"].Visible = false;
                if (dgvRandevu.Columns.Contains("SahipAdi")) dgvRandevu.Columns["SahipAdi"].Visible = false;
                // Satır renklendirme: geçmiş gri, yaklaşan yeşil
                foreach (DataGridViewRow r in dgvRandevu.Rows)
                {
                    if (r.Cells["RandevuTarihi"].Value != null)
                    {
                        var tarih = Convert.ToDateTime(r.Cells["RandevuTarihi"].Value);
                        if (tarih.Date < DateTime.Today)
                            r.DefaultCellStyle.ForeColor = Color.Gray;
                        else if (tarih.Date == DateTime.Today)
                            r.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
                    }
                }
            };
            scroll.Controls.Add(dgvRandevu);
            cy += 260;

            if (randevular.Count == 0)
                scroll.Controls.Add(new Label { Text = "Henüz randevu kaydınız bulunmuyor.", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, Location = new Point(20, cy - 250), AutoSize = true });
        }

        /// <summary>
        /// Belirtilen panele istatistik kartı ekler.
        /// </summary>
        private void KartOlusturAt(Panel parent, string baslik, string deger, Color renk, int x, int y)
        {
            Panel kart = new Panel { Location = new Point(x, y), Size = new Size(195, 120), BackColor = renk };
            kart.Controls.Add(new Label { Text = baslik, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(255, 255, 255, 200), Location = new Point(15, 15), AutoSize = true });
            kart.Controls.Add(new Label { Text = deger, Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 55), AutoSize = true });
            parent.Controls.Add(kart);
        }

        /// <summary>
        /// Stillendirilmiş DataGridView oluşturur (tekrar kullanım için).
        /// </summary>
        private DataGridView StilliDgv(Point p, Size s)
        {
            var d = new DataGridView
            {
                Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
                AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9.5F),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            d.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            return d;
        }

        /// <summary>
        /// Dashboard istatistik kartı oluşturur.
        /// </summary>
        private void KartOlustur(string baslik, string deger, Color renk, int x)
        {
            Panel kart = new Panel
            {
                Location = new Point(x, 20),
                Size = new Size(195, 120),
                BackColor = renk
            };

            Label lblKartBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblKartDeger = new Label
            {
                Text = deger,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 55),
                AutoSize = true
            };

            kart.Controls.Add(lblKartBaslik);
            kart.Controls.Add(lblKartDeger);
            pnlIcerik.Controls.Add(kart);
        }

        /// <summary>
        /// İçerik paneline alt form yükler (MDI-benzeri davranış).
        /// </summary>
        private void IcerikFormAc(Form form)
        {
            pnlIcerik.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(form);
            form.Show();
        }

        /// <summary>
        /// Sistemden çıkış yapar.
        /// </summary>
        private void CikisYap()
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Oturum.AktifKullanici = null;
                Application.Exit();
            }
        }
    }
}






