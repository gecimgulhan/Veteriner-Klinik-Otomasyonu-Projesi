using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;
using System.Collections.Generic;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Hayvan (hasta) yönetim ekranı. CRUD + arama + tıbbi geçmiş görüntüleme.
    /// </summary>
    public partial class FrmHayvanlar : Form
    {
        private readonly HayvanBLL _bll = new();
        private readonly SahipBLL _sahipBll = new();
        private readonly AsiBLL _asiBll = new();
        private readonly TedaviBLL _tedaviBll = new();
        private DataGridView dgv = null!;
        private TextBox txtArama = null!, txtHayvanAdi = null!, txtIrk = null!, txtRenk = null!, txtChip = null!;
        private ComboBox cmbTur = null!, cmbCinsiyet = null!, cmbSahip = null!;
        private DateTimePicker dtpDogum = null!;
        private NumericUpDown nudKilo = null!;
        private int seciliId = 0;
        private FlowLayoutPanel flpHayvanlar = null!;

        public FrmHayvanlar()
        {
            InitializeComponent();
            UIHelper.ArkaPlanUygula(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Hayvan Yönetimi";

            // Başlık
            var lbl = new Label { Text = "🐾 Hayvan (Hasta) Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true };
            Controls.Add(lbl);

            // Arama
            txtArama = new TextBox { Location = new Point(20, 55), Size = new Size(300, 30), Font = new Font("Segoe UI", 10F),
                PlaceholderText = "🔍 Hayvan adı, tür veya chip ile ara..." };
            txtArama.TextChanged += (s, e) => Listele();
            Controls.Add(txtArama);

            // Form alanları paneli
            var pnlForm = new Panel { Location = new Point(20, 95), Size = new Size(1150, 170), BackColor = Color.White };
            Controls.Add(pnlForm);

            int y = 10;
            // Satır 1
            pnlForm.Controls.Add(new Label { Text = "Sahip:", Location = new Point(10, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            cmbSahip = new ComboBox { Location = new Point(80, y), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(cmbSahip);

            pnlForm.Controls.Add(new Label { Text = "Hayvan Adı:", Location = new Point(300, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            txtHayvanAdi = new TextBox { Location = new Point(390, y), Size = new Size(150, 28), Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(txtHayvanAdi);

            pnlForm.Controls.Add(new Label { Text = "Tür:", Location = new Point(560, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            cmbTur = new ComboBox { Location = new Point(600, y), Size = new Size(120, 28), Font = new Font("Segoe UI", 9F) };
            cmbTur.Items.AddRange(new object[] { "Kedi", "Köpek", "Kuş", "Hamster", "Tavşan", "Kaplumbağa", "Balık", "Diğer" });
            pnlForm.Controls.Add(cmbTur);

            y = 50;
            pnlForm.Controls.Add(new Label { Text = "Irk:", Location = new Point(10, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            txtIrk = new TextBox { Location = new Point(80, y), Size = new Size(200, 28), Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(txtIrk);

            pnlForm.Controls.Add(new Label { Text = "Cinsiyet:", Location = new Point(300, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            cmbCinsiyet = new ComboBox { Location = new Point(390, y), Size = new Size(150, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F) };
            cmbCinsiyet.Items.AddRange(new object[] { "Erkek", "Dişi" });
            pnlForm.Controls.Add(cmbCinsiyet);

            pnlForm.Controls.Add(new Label { Text = "Doğum:", Location = new Point(560, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            dtpDogum = new DateTimePicker { Location = new Point(620, y), Size = new Size(140, 28), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            pnlForm.Controls.Add(dtpDogum);

            y = 90;
            pnlForm.Controls.Add(new Label { Text = "Kilo:", Location = new Point(10, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            nudKilo = new NumericUpDown { Location = new Point(80, y), Size = new Size(100, 28), DecimalPlaces = 2, Maximum = 9999, Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(nudKilo);

            pnlForm.Controls.Add(new Label { Text = "Renk:", Location = new Point(200, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            txtRenk = new TextBox { Location = new Point(250, y), Size = new Size(130, 28), Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(txtRenk);

            pnlForm.Controls.Add(new Label { Text = "Chip No:", Location = new Point(400, y+3), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            txtChip = new TextBox { Location = new Point(470, y), Size = new Size(160, 28), Font = new Font("Segoe UI", 9F) };
            pnlForm.Controls.Add(txtChip);

            // Butonlar
            y = 130;
            var btnEkle = CreateBtn("Ekle", Color.FromArgb(46, 204, 113), new Point(10, y));
            btnEkle.Click += BtnEkle_Click;
            pnlForm.Controls.Add(btnEkle);

            var btnGuncelle = CreateBtn("Güncelle", Color.FromArgb(52, 152, 219), new Point(130, y));
            btnGuncelle.Click += BtnGuncelle_Click;
            pnlForm.Controls.Add(btnGuncelle);

            var btnSil = CreateBtn("Sil", Color.FromArgb(231, 76, 60), new Point(250, y));
            btnSil.Click += BtnSil_Click;
            pnlForm.Controls.Add(btnSil);

            var btnTemizle = CreateBtn("Temizle", Color.FromArgb(149, 165, 166), new Point(370, y));
            btnTemizle.Click += (s, e) => Temizle();
            pnlForm.Controls.Add(btnTemizle);

            var btnGecmis = CreateBtn("Tıbbi Geçmiş", Color.FromArgb(155, 89, 182), new Point(490, y));
            btnGecmis.Size = new Size(140, 35);
            btnGecmis.Click += BtnTibbiGecmis_Click;
            pnlForm.Controls.Add(btnGecmis);

            // HayvanSahibi: sahip alanını gizle, başlığı ve butonları düzenle
            if (Oturum.HayvanSahibiMi)
            {
                pnlForm.Visible = false;
                txtArama.Visible = false;
                lbl.Text = "🐾 Hayvanlarım";
            }

            // DataGridView
            dgv = new DataGridView
            {
                Location = new Point(20, 275), Size = new Size(1150, 350), BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true,
                Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false; dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv.CellClick += Dgv_CellClick;
            dgv.DataBindingComplete += (s, e) =>
            {
                if (Oturum.HayvanSahibiMi)
                {
                    if (dgv.Columns.Contains("SahipAdi")) dgv.Columns["SahipAdi"].Visible = false;
                    if (dgv.Columns.Contains("SahipID")) dgv.Columns["SahipID"].Visible = false;
                    if (dgv.Columns.Contains("KayitTarihi")) dgv.Columns["KayitTarihi"].Visible = false;
                }
                else
                {
                    if (dgv.Columns.Contains("SahipID")) dgv.Columns["SahipID"].Visible = false;
                }
            };
            Controls.Add(dgv);

            flpHayvanlar = new FlowLayoutPanel { Location = new Point(20, 60), Size = new Size(1150, 600), AutoScroll = true, Visible = false };
            Controls.Add(flpHayvanlar);

            if (Oturum.HayvanSahibiMi) {
                dgv.Visible = false;
                flpHayvanlar.Visible = true;
            }

            this.Load += (s, e) => { SahipleriYukle(); Listele(); };
            this.ResumeLayout(false);
        }

        private Button CreateBtn(string text, Color bg, Point loc) => new Button
        {
            Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Location = loc, Size = new Size(110, 35), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        private void SahipleriYukle()
        {
            try
            {
                cmbSahip.DisplayMember = "TamAd";
                cmbSahip.ValueMember = "SahipID";

                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                {
                    // HayvanSahibi sadece kendi kaydını görür
                    var sahip = _sahipBll.GetirById(Oturum.SahipID);
                    if (sahip != null)
                        cmbSahip.DataSource = new List<VeterinerKlinik.Entities.Sahip> { sahip };
                }
                else
                {
                    var sahipler = _sahipBll.TumunuListele();
                    cmbSahip.DataSource = sahipler;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Sahipler yüklenemedi: {ex.Message}"); }
        }

        private void Listele()
        {
            try
            {
                List<VeterinerKlinik.Entities.Hayvan> liste;

                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                {
                    flpHayvanlar.Controls.Clear();
                    liste = _bll.SahipHayvanlariniListele(Oturum.SahipID);
                    foreach (var h in liste)
                    {
                        var kart = new Panel { Size = new Size(250, 160), BackColor = Color.White, Margin = new Padding(10) };
                        kart.Paint += (s, ev) => { using var pen = new Pen(Color.FromArgb(220, 225, 230), 1); ev.Graphics.DrawRectangle(pen, 0, 0, kart.Width - 1, kart.Height - 1); };

                        string turEmoji = h.Tur.ToLower() switch { "kedi" => "🐱", "köpek" => "🐶", "kuş" => "🐦", "hamster" => "🐹", "tavşan" => "🐰", "balık" => "🐠", _ => "🐾" };
                        kart.Controls.Add(new Label { Text = turEmoji, Font = new Font("Segoe UI", 28F), Location = new Point(10, 10), AutoSize = true });
                        kart.Controls.Add(new Label { Text = h.HayvanAdi, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(10, 65), AutoSize = true });
                        kart.Controls.Add(new Label { Text = $"{h.Tur} • {h.Irk}", Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray, Location = new Point(10, 95), AutoSize = true });
                        kart.Controls.Add(new Label { Text = $"{h.Cinsiyet} • {h.Yas} yaş • {h.Kilo:0.#} kg", Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(10, 115), AutoSize = true });

                        var btnGecmis = new Button { Text = "Geçmiş", Size = new Size(70, 26), Location = new Point(170, 125), BackColor = Color.FromArgb(155, 89, 182), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8F), Cursor = Cursors.Hand };
                        btnGecmis.FlatAppearance.BorderSize = 0;
                        btnGecmis.Click += (s, ev) => { seciliId = h.HayvanID; txtHayvanAdi.Text = h.HayvanAdi; BtnTibbiGecmis_Click(s, ev); };
                        kart.Controls.Add(btnGecmis);

                        flpHayvanlar.Controls.Add(kart);
                    }
                    if (liste.Count == 0)
                        flpHayvanlar.Controls.Add(new Label { Text = "Henüz kayıtlı hayvanınız bulunmuyor.", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray, AutoSize = true, Margin = new Padding(10) });
                }
                else
                {
                    liste = string.IsNullOrWhiteSpace(txtArama.Text)
                        ? _bll.TumunuListele() : _bll.Ara(txtArama.Text);
                    dgv.DataSource = liste;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Listeleme hatası: {ex.Message}"); }
        }

        private void BtnEkle_Click(object? s, EventArgs e)
        {
            try
            {
                _bll.Ekle(FormToEntity(), Oturum.KullaniciID);
                MessageBox.Show("Hayvan başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle(); Listele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnGuncelle_Click(object? s, EventArgs e)
        {
            if (seciliId == 0) { MessageBox.Show("Güncellenecek kayıt seçin!"); return; }
            try
            {
                var h = FormToEntity(); h.HayvanID = seciliId;
                _bll.Guncelle(h, Oturum.KullaniciID);
                MessageBox.Show("Hayvan başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle(); Listele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnSil_Click(object? s, EventArgs e)
        {
            if (seciliId == 0) { MessageBox.Show("Silinecek kayıt seçin!"); return; }
            if (MessageBox.Show("Bu hayvan ve ilişkili tüm kayıtları (randevular, aşılar, tedaviler, ödemeler, hatırlatmalar) kalıcı olarak silinecektir.\n\nDevam etmek istiyor musunuz?", "⚠️ Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    _bll.Sil(seciliId, Oturum.KullaniciID);
                    MessageBox.Show("Kayıt silindi."); Temizle(); Listele();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        /// <summary>
        /// Seçilen hayvanın tıbbi geçmişini (aşılar + tedaviler) gösterir.
        /// </summary>
        private void BtnTibbiGecmis_Click(object? s, EventArgs e)
        {
            if (seciliId == 0) { MessageBox.Show("Bir hayvan seçin!"); return; }
            try
            {
                var asilar = _asiBll.HayvanAsilari(seciliId);
                var tedaviler = _tedaviBll.HayvanTedavileri(seciliId);

                string bilgi = $"=== {txtHayvanAdi.Text} - Tıbbi Geçmiş ===\n\n";
                bilgi += "📋 AŞILAR:\n" + new string('-', 40) + "\n";
                foreach (var a in asilar)
                    bilgi += $"• {a.UygulamaTarihi:dd.MM.yyyy} - {a.AsiAdi}\n";
                if (asilar.Count == 0) bilgi += "Aşı kaydı bulunmuyor.\n";

                bilgi += $"\n💊 TEDAVİLER:\n" + new string('-', 40) + "\n";
                foreach (var t in tedaviler)
                    bilgi += $"• {t.TedaviTarihi:dd.MM.yyyy} - {t.Tani} -> {t.UygulananTedavi}\n";
                if (tedaviler.Count == 0) bilgi += "Tedavi kaydı bulunmuyor.\n";

                MessageBox.Show(bilgi, "Tıbbi Geçmiş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Tıbbi geçmiş yüklenemedi: {ex.Message}"); }
        }

        private void Dgv_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(row.Cells["HayvanID"].Value);
            txtHayvanAdi.Text = row.Cells["HayvanAdi"].Value?.ToString();
            cmbTur.Text = row.Cells["Tur"].Value?.ToString();
            txtIrk.Text = row.Cells["Irk"].Value?.ToString();
            cmbCinsiyet.Text = row.Cells["Cinsiyet"].Value?.ToString();
            dtpDogum.Value = Convert.ToDateTime(row.Cells["DogumTarihi"].Value);
            nudKilo.Value = Convert.ToDecimal(row.Cells["Kilo"].Value);
            txtRenk.Text = row.Cells["Renk"].Value?.ToString();
            txtChip.Text = row.Cells["ChipNumarasi"].Value?.ToString();
            cmbSahip.SelectedValue = Convert.ToInt32(row.Cells["SahipID"].Value);
        }

        private Hayvan FormToEntity() => new Hayvan
        {
            SahipID = (int)(cmbSahip.SelectedValue ?? 0),
            HayvanAdi = txtHayvanAdi.Text.Trim(),
            Tur = cmbTur.Text.Trim(),
            Irk = txtIrk.Text.Trim(),
            Cinsiyet = cmbCinsiyet.Text,
            DogumTarihi = dtpDogum.Value,
            Kilo = nudKilo.Value,
            Renk = txtRenk.Text.Trim(),
            ChipNumarasi = txtChip.Text.Trim()
        };

        private void Temizle()
        {
            seciliId = 0;
            txtHayvanAdi.Clear(); txtIrk.Clear(); txtRenk.Clear(); txtChip.Clear();
            cmbTur.SelectedIndex = -1; cmbCinsiyet.SelectedIndex = -1;
            dtpDogum.Value = DateTime.Today; nudKilo.Value = 0;
        }
    }
}







