using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Randevu yönetim ekranı. Çakışma kontrolü iş mantığı katmanında yapılır.
    /// HayvanSahibi için veteriner boş saat gösterimi ile randevu alma.
    /// </summary>
    public partial class FrmRandevular : Form
    {
        private readonly RandevuBLL _bll = new();
        private readonly HayvanBLL _hayvanBll = new();
        private readonly KullaniciBLL _kullaniciBll = new();
        private DataGridView dgv = null!;
        private ComboBox cmbHayvan = null!, cmbVeteriner = null!, cmbDurum = null!;
        private DateTimePicker dtpTarih = null!;
        private ComboBox cmbSaat = null!;
        private TextBox txtAciklama = null!;
        private Label? lblMusaitlik;
        private int seciliId = 0;
        private bool sahipMi;

        public FrmRandevular()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Randevu Yönetimi";

            sahipMi = Oturum.HayvanSahibiMi;
            Controls.Add(new Label { Text = sahipMi ? "📅 Randevu Al" : "📅 Randevu Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var pnl = new Panel { Location = new Point(20, 55), Size = new Size(1050, sahipMi ? 150 : 130), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = sahipMi ? "Hayvanım:" : "Hayvan:", Location = new Point(10, 13), AutoSize = true, Font = new Font("Segoe UI", 9.5F) });
            cmbHayvan = new ComboBox { Location = new Point(90, 10), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbHayvan);
            pnl.Controls.Add(new Label { Text = "Veteriner:", Location = new Point(310, 13), AutoSize = true, Font = new Font("Segoe UI", 9.5F) });
            cmbVeteriner = new ComboBox { Location = new Point(390, 10), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbVeteriner);

            pnl.Controls.Add(new Label { Text = "Tarih:", Location = new Point(10, 53), AutoSize = true, Font = new Font("Segoe UI", 9.5F) });
            dtpTarih = new DateTimePicker { Location = new Point(90, 50), Size = new Size(150, 28), Format = DateTimePickerFormat.Short }; pnl.Controls.Add(dtpTarih);
            if (sahipMi) dtpTarih.MinDate = DateTime.Today;

            pnl.Controls.Add(new Label { Text = "Saat:", Location = new Point(260, 53), AutoSize = true, Font = new Font("Segoe UI", 9.5F) });
            cmbSaat = new ComboBox { Location = new Point(310, 50), Size = new Size(100, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbSaat);

            var lblDurum = new Label { Text = "Durum:", Location = new Point(430, 53), AutoSize = true };
            pnl.Controls.Add(lblDurum);
            cmbDurum = new ComboBox { Location = new Point(490, 50), Size = new Size(120, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbDurum);
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Tamamlandı", "İptal" }); cmbDurum.SelectedIndex = 0;

            pnl.Controls.Add(new Label { Text = "Açıklama:", Location = new Point(630, 13), AutoSize = true, Font = new Font("Segoe UI", 9.5F) });
            txtAciklama = new TextBox { Location = new Point(710, 10), Size = new Size(200, 28), PlaceholderText = "Randevu nedeni..." }; pnl.Controls.Add(txtAciklama);

            var btnE = Btn(sahipMi ? "✅ Randevu Al" : "Ekle", Color.FromArgb(46, 204, 113), new Point(10, sahipMi ? 110 : 93));
            if (sahipMi) btnE.Size = new Size(150, 34);
            btnE.Click += (s, e) => Ekle(); pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(120, 93)); btnG.Click += (s, e) => Guncelle(); pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(230, 93)); btnS.Click += (s, e) => Sil(); pnl.Controls.Add(btnS);
            var btnT = Btn("Temizle", Color.FromArgb(149, 165, 166), new Point(340, 93)); btnT.Click += (s, e) => Temizle(); pnl.Controls.Add(btnT);

            cmbVeteriner.SelectedIndexChanged += (s, e) => MusaitSaatleriGuncelle();
            dtpTarih.ValueChanged += (s, e) => MusaitSaatleriGuncelle();

            if (sahipMi)
            {
                btnG.Visible = false; btnS.Visible = false; btnT.Visible = false;
                cmbDurum.Visible = false; lblDurum.Visible = false;
                lblMusaitlik = new Label { Text = "", Font = new Font("Segoe UI", 9F, FontStyle.Italic), ForeColor = Color.FromArgb(46, 204, 113), Location = new Point(180, 115), AutoSize = true };
                pnl.Controls.Add(lblMusaitlik);
            }

            int dgvTop = sahipMi ? 215 : 195;
            dgv = DgvOlustur(new Point(20, dgvTop), new Size(1050, sahipMi ? 380 : 400));
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || sahipMi) return;
                var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["RandevuID"].Value);
                cmbHayvan.SelectedValue = Convert.ToInt32(r.Cells["HayvanID"].Value);
                cmbVeteriner.SelectedValue = Convert.ToInt32(r.Cells["VeterinerID"].Value);
                dtpTarih.Value = Convert.ToDateTime(r.Cells["RandevuTarihi"].Value);
                cmbSaat.Text = ((TimeSpan)r.Cells["RandevuSaati"].Value).ToString(@"hh\:mm");
                cmbDurum.Text = r.Cells["Durum"].Value?.ToString();
                txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString();
            };
            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.Columns.Contains("RandevuID")) dgv.Columns["RandevuID"].Visible = false;
                if (dgv.Columns.Contains("HayvanID")) dgv.Columns["HayvanID"].Visible = false;
                if (dgv.Columns.Contains("VeterinerID")) dgv.Columns["VeterinerID"].Visible = false;
                if (sahipMi && dgv.Columns.Contains("SahipAdi")) dgv.Columns["SahipAdi"].Visible = false;
            };
            Controls.Add(dgv);

            this.Load += (s, e) => { CombolariYukle(); MusaitSaatleriGuncelle(); Listele(); };
            this.ResumeLayout(false);
        }

        private void MusaitSaatleriGuncelle()
        {
            cmbSaat.Items.Clear();
            int vetId = cmbVeteriner.SelectedValue is int v ? v : 0;
            if (vetId <= 0) { SaatleriDoldur(new List<TimeSpan>()); return; }
            try
            {
                var doluSaatler = _bll.VeterinerDoluSaatler(vetId, dtpTarih.Value.Date);

                // Güncellenmekte olan randevunun kendi saatini muhafaza et
                TimeSpan? mevcutRandevuSaati = null;
                if (seciliId > 0 && dgv.CurrentRow != null)
                {
                    DateTime gridTarih = Convert.ToDateTime(dgv.CurrentRow.Cells["RandevuTarihi"].Value).Date;
                    if (gridTarih == dtpTarih.Value.Date)
                    {
                        mevcutRandevuSaati = (TimeSpan)dgv.CurrentRow.Cells["RandevuSaati"].Value;
                    }
                }

                SaatleriDoldur(doluSaatler, mevcutRandevuSaati);
                int bos = cmbSaat.Items.Count;
                if (lblMusaitlik != null)
                {
                    lblMusaitlik.Text = bos > 0 ? $"✅ {bos} müsait saat mevcut" : "❌ Bu tarihte müsait saat yok";
                    lblMusaitlik.ForeColor = bos > 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
                }
            }
            catch { SaatleriDoldur(new List<TimeSpan>()); }
        }

        private void SaatleriDoldur(List<TimeSpan> doluSaatler, TimeSpan? mevcutRandevuSaati = null)
        {
            cmbSaat.Items.Clear();
            DateTime secilenTarih = dtpTarih.Value.Date;
            TimeSpan simdi = DateTime.Now.TimeOfDay;

            for (int h = 9; h <= 18; h++)
            {
                TimeSpan t1 = new TimeSpan(h, 0, 0);
                TimeSpan t2 = new TimeSpan(h, 30, 0);
                string s1 = $"{h:D2}:00", s2 = $"{h:D2}:30";

                bool d1 = doluSaatler.Contains(t1);
                bool d2 = doluSaatler.Contains(t2);

                // Bu saat zaten güncellenen randevunun kendi saatiyse dolu/geçmiş olsa bile koru
                bool isMevcut1 = mevcutRandevuSaati.HasValue && mevcutRandevuSaati.Value == t1;
                bool isMevcut2 = mevcutRandevuSaati.HasValue && mevcutRandevuSaati.Value == t2;

                bool gecmis1 = (secilenTarih == DateTime.Today && t1 < simdi) && !isMevcut1;
                bool gecmis2 = (secilenTarih == DateTime.Today && t2 < simdi) && !isMevcut2;

                if (sahipMi)
                {
                    if ((!d1 || isMevcut1) && !gecmis1) cmbSaat.Items.Add(s1);
                    if ((!d2 || isMevcut2) && !gecmis2) cmbSaat.Items.Add(s2);
                }
                else
                {
                    if (!gecmis1) cmbSaat.Items.Add(s1);
                    if (!gecmis2) cmbSaat.Items.Add(s2);
                }
            }
            if (cmbSaat.Items.Count > 0) cmbSaat.SelectedIndex = 0;
        }

        private void CombolariYukle()
        {
            try
            {
                cmbHayvan.DisplayMember = "HayvanAdi"; cmbHayvan.ValueMember = "HayvanID";
                if (sahipMi && Oturum.SahipID > 0)
                    cmbHayvan.DataSource = _hayvanBll.SahipHayvanlariniListele(Oturum.SahipID);
                else
                    cmbHayvan.DataSource = _hayvanBll.TumunuListele();
                cmbVeteriner.DisplayMember = "TamAd"; cmbVeteriner.ValueMember = "KullaniciID";
                cmbVeteriner.DataSource = _kullaniciBll.RoleGoreListele("Veteriner");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Listele()
        {
            try
            {
                if (sahipMi && Oturum.SahipID > 0) dgv.DataSource = _bll.SahipleGoreListele(Oturum.SahipID);
                else dgv.DataSource = _bll.TumunuListele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private Randevu FormToEntity() => new Randevu
        {
            RandevuID = seciliId, HayvanID = (int)(cmbHayvan.SelectedValue ?? 0), VeterinerID = (int)(cmbVeteriner.SelectedValue ?? 0),
            RandevuTarihi = dtpTarih.Value.Date, RandevuSaati = TimeSpan.Parse(cmbSaat.Text),
            Durum = sahipMi ? "Bekliyor" : cmbDurum.Text, Aciklama = txtAciklama.Text.Trim()
        };

        private void Ekle()
        {
            try
            {
                if (cmbSaat.Items.Count == 0 || cmbSaat.SelectedIndex < 0) { MessageBox.Show("Lütfen müsait bir saat seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                _bll.Ekle(FormToEntity(), Oturum.KullaniciID);
                MessageBox.Show(sahipMi ? "✅ Randevunuz başarıyla alındı!" : "Randevu eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle(); Listele(); if (sahipMi) MusaitSaatleriGuncelle();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void Guncelle() { if (seciliId == 0) { MessageBox.Show("Seçin!"); return; } try { _bll.Guncelle(FormToEntity(), Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Temizle(); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Sil() { if (seciliId == 0) { MessageBox.Show("Seçin!"); return; } if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); Temizle(); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }
        private void Temizle() { seciliId = 0; cmbHayvan.SelectedIndex = cmbHayvan.Items.Count > 0 ? 0 : -1; cmbVeteriner.SelectedIndex = cmbVeteriner.Items.Count > 0 ? 0 : -1; dtpTarih.Value = DateTime.Today; cmbSaat.SelectedIndex = cmbSaat.Items.Count > 0 ? 0 : -1; cmbDurum.SelectedIndex = 0; txtAciklama.Clear(); }

        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(105, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

