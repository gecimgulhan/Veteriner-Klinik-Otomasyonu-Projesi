using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Aşı yönetim ekranı. Hizmet seçilince otomatik ödeme kaydı oluşturulur.
    /// </summary>
    public partial class FrmAsilar : Form
    {
        private readonly AsiBLL _bll = new();
        private readonly HayvanBLL _hayvanBll = new();
        private readonly HizmetBLL _hizmetBll = new();
        private DataGridView dgv = null!;
        private ComboBox cmbHayvan = null!, cmbHizmet = null!;
        private TextBox txtAsiAdi = null!, txtNotlar = null!;
        private DateTimePicker dtpUygulama = null!, dtpSonraki = null!;
        private CheckBox chkSonraki = null!;
        private int seciliId = 0;

        public FrmAsilar()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Aşı Yönetimi";

            bool sahipMi = Oturum.HayvanSahibiMi;
            Controls.Add(new Label { Text = sahipMi ? "💉 Aşı Takibi" : "💉 Aşı Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var pnl = new Panel { Location = new Point(20, 55), Size = new Size(1050, 130), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "Hayvan:", Location = new Point(10, 13), AutoSize = true });
            cmbHayvan = new ComboBox { Location = new Point(80, 10), Size = new Size(180, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbHayvan);
            pnl.Controls.Add(new Label { Text = "Aşı Adı:", Location = new Point(280, 13), AutoSize = true });
            txtAsiAdi = new TextBox { Location = new Point(350, 10), Size = new Size(160, 28) }; pnl.Controls.Add(txtAsiAdi);
            pnl.Controls.Add(new Label { Text = "Hizmet:", Location = new Point(530, 13), AutoSize = true });
            cmbHizmet = new ComboBox { Location = new Point(590, 10), Size = new Size(150, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbHizmet);

            pnl.Controls.Add(new Label { Text = "Uygulama:", Location = new Point(10, 53), AutoSize = true });
            dtpUygulama = new DateTimePicker { Location = new Point(100, 50), Size = new Size(140, 28), Format = DateTimePickerFormat.Short }; pnl.Controls.Add(dtpUygulama);
            chkSonraki = new CheckBox { Text = "Sonraki Aşı:", Location = new Point(260, 53), AutoSize = true, Checked = true }; pnl.Controls.Add(chkSonraki);
            dtpSonraki = new DateTimePicker { Location = new Point(370, 50), Size = new Size(140, 28), Format = DateTimePickerFormat.Short }; pnl.Controls.Add(dtpSonraki);
            pnl.Controls.Add(new Label { Text = "Not:", Location = new Point(530, 53), AutoSize = true });
            txtNotlar = new TextBox { Location = new Point(570, 50), Size = new Size(170, 28) }; pnl.Controls.Add(txtNotlar);

            var btnE = Btn("Ekle", Color.FromArgb(46, 204, 113), new Point(10, 93)); btnE.Click += (s, e) => Ekle(); pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(120, 93)); btnG.Click += (s, e) => Guncelle(); pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(230, 93)); btnS.Click += (s, e) => Sil(); pnl.Controls.Add(btnS);

            if (sahipMi) { pnl.Visible = false; }

            int dgvTop = sahipMi ? 55 : 195;
            dgv = DgvOlustur(new Point(20, dgvTop), new Size(1050, sahipMi ? 540 : 400));
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0 || sahipMi) return; var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["AsiID"].Value);
                cmbHayvan.SelectedValue = Convert.ToInt32(r.Cells["HayvanID"].Value); txtAsiAdi.Text = r.Cells["AsiAdi"].Value?.ToString();
                dtpUygulama.Value = Convert.ToDateTime(r.Cells["UygulamaTarihi"].Value); txtNotlar.Text = r.Cells["Notlar"].Value?.ToString();
                if (r.Cells["SonrakiAsiTarihi"].Value != DBNull.Value) { chkSonraki.Checked = true; dtpSonraki.Value = Convert.ToDateTime(r.Cells["SonrakiAsiTarihi"].Value); } else chkSonraki.Checked = false;
                if (r.Cells["HizmetID"].Value != DBNull.Value) cmbHizmet.SelectedValue = Convert.ToInt32(r.Cells["HizmetID"].Value); };
            dgv.DataBindingComplete += (s, e) =>
            {
                if (sahipMi)
                {
                    if (dgv.Columns.Contains("AsiID")) dgv.Columns["AsiID"].Visible = false;
                    if (dgv.Columns.Contains("HayvanID")) dgv.Columns["HayvanID"].Visible = false;
                    if (dgv.Columns.Contains("HizmetID")) dgv.Columns["HizmetID"].Visible = false;
                }
            };
            Controls.Add(dgv);

            this.Load += (s, e) => { try { cmbHayvan.DisplayMember = "HayvanAdi"; cmbHayvan.ValueMember = "HayvanID";
                if (sahipMi && Oturum.SahipID > 0)
                    cmbHayvan.DataSource = _hayvanBll.SahipHayvanlariniListele(Oturum.SahipID);
                else
                    cmbHayvan.DataSource = _hayvanBll.TumunuListele();
                cmbHizmet.DisplayMember = "HizmetAdi"; cmbHizmet.ValueMember = "HizmetID"; cmbHizmet.DataSource = _hizmetBll.TumunuListele(); } catch { } Listele(); };

            this.ResumeLayout(false);
        }

        private Asi FormToEntity() => new Asi { AsiID = seciliId, HayvanID = (int)(cmbHayvan.SelectedValue ?? 0), AsiAdi = txtAsiAdi.Text.Trim(),
            UygulamaTarihi = dtpUygulama.Value, SonrakiAsiTarihi = chkSonraki.Checked ? dtpSonraki.Value : null,
            Notlar = txtNotlar.Text.Trim(), HizmetID = cmbHizmet.SelectedValue != null ? (int?)cmbHizmet.SelectedValue : null };

        private void Listele()
        {
            try
            {
                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                    dgv.DataSource = _bll.SahipleGoreListele(Oturum.SahipID);
                else
                    dgv.DataSource = _bll.TumunuListele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Ekle() { try { _bll.Ekle(FormToEntity(), Oturum.KullaniciID); MessageBox.Show("Aşı eklendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Guncelle() { if (seciliId == 0) { MessageBox.Show("Seçin!"); return; } try { _bll.Guncelle(FormToEntity(), Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Sil() { if (seciliId == 0) return; if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }

        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(105, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

