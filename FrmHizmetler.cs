using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Hizmet yönetim ekranı.
    /// </summary>
    public partial class FrmHizmetler : Form
    {
        private readonly HizmetBLL _bll = new();
        private DataGridView dgv = null!;
        private TextBox txtAdi = null!, txtAciklama = null!;
        private ComboBox cmbKategori = null!;
        private NumericUpDown nudUcret = null!;
        private int seciliId = 0;

        public FrmHizmetler()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Hizmet Yönetimi";

            Controls.Add(new Label { Text = "🏥 Hizmet Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var pnl = new Panel { Location = new Point(20, 55), Size = new Size(1000, 100), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "Hizmet Adı:", Location = new Point(10, 13), AutoSize = true });
            txtAdi = new TextBox { Location = new Point(100, 10), Size = new Size(180, 28) }; pnl.Controls.Add(txtAdi);
            pnl.Controls.Add(new Label { Text = "Kategori:", Location = new Point(300, 13), AutoSize = true });
            cmbKategori = new ComboBox { Location = new Point(370, 10), Size = new Size(140, 28) }; pnl.Controls.Add(cmbKategori);
            cmbKategori.Items.AddRange(new object[] { "Muayene", "Aşı", "Ameliyat", "Laboratuvar", "Görüntüleme", "Diğer" });
            pnl.Controls.Add(new Label { Text = "Ücret:", Location = new Point(530, 13), AutoSize = true });
            nudUcret = new NumericUpDown { Location = new Point(580, 10), Size = new Size(110, 28), DecimalPlaces = 2, Maximum = 99999 }; pnl.Controls.Add(nudUcret);

            pnl.Controls.Add(new Label { Text = "Açıklama:", Location = new Point(10, 53), AutoSize = true });
            txtAciklama = new TextBox { Location = new Point(100, 50), Size = new Size(300, 28) }; pnl.Controls.Add(txtAciklama);

            var btnE = Btn("Ekle", Color.FromArgb(46, 204, 113), new Point(420, 50)); btnE.Click += (s, e) => { try { _bll.Ekle(new Hizmet { HizmetAdi = txtAdi.Text.Trim(), Kategori = cmbKategori.Text, Ucret = nudUcret.Value, Aciklama = txtAciklama.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Eklendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }; pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(530, 50)); btnG.Click += (s, e) => { if (seciliId == 0) return; try { _bll.Guncelle(new Hizmet { HizmetID = seciliId, HizmetAdi = txtAdi.Text.Trim(), Kategori = cmbKategori.Text, Ucret = nudUcret.Value, Aciklama = txtAciklama.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }; pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(640, 50)); btnS.Click += (s, e) => { if (seciliId == 0) return; if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); MessageBox.Show("Silindi!"); seciliId = 0; Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }; pnl.Controls.Add(btnS);

            dgv = DgvOlustur(new Point(20, 165), new Size(1000, 430));
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["HizmetID"].Value);
                txtAdi.Text = r.Cells["HizmetAdi"].Value?.ToString(); cmbKategori.Text = r.Cells["Kategori"].Value?.ToString();
                nudUcret.Value = Convert.ToDecimal(r.Cells["Ucret"].Value); txtAciklama.Text = r.Cells["Aciklama"].Value?.ToString(); };
            Controls.Add(dgv);

            this.Load += (s, e) => Listele();
            this.ResumeLayout(false);
        }

        private void Listele() { try { dgv.DataSource = _bll.TumunuListele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(105, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

