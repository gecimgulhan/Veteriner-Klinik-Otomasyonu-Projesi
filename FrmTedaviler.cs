using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Tedavi yönetim ekranı.
    /// </summary>
    public partial class FrmTedaviler : Form
    {
        private readonly TedaviBLL _bll = new();
        private readonly HayvanBLL _hayvanBll = new();
        private readonly KullaniciBLL _kullaniciBll = new();
        private readonly HizmetBLL _hizmetBll = new();
        private DataGridView dgv = null!;
        private ComboBox cmbHayvan = null!, cmbVeteriner = null!, cmbHizmet = null!;
        private TextBox txtTani = null!, txtTedavi = null!, txtRecete = null!, txtNotlar = null!;
        private DateTimePicker dtpTarih = null!;
        private int seciliId = 0;

        public FrmTedaviler()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Tedavi Yönetimi";

            Controls.Add(new Label { Text = "💊 Tedavi Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var pnl = new Panel { Location = new Point(20, 55), Size = new Size(1100, 160), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "Hayvan:", Location = new Point(10, 13), AutoSize = true });
            cmbHayvan = new ComboBox { Location = new Point(80, 10), Size = new Size(170, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbHayvan);
            pnl.Controls.Add(new Label { Text = "Veteriner:", Location = new Point(270, 13), AutoSize = true });
            cmbVeteriner = new ComboBox { Location = new Point(350, 10), Size = new Size(170, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbVeteriner);
            pnl.Controls.Add(new Label { Text = "Tarih:", Location = new Point(540, 13), AutoSize = true });
            dtpTarih = new DateTimePicker { Location = new Point(590, 10), Size = new Size(140, 28), Format = DateTimePickerFormat.Short }; pnl.Controls.Add(dtpTarih);

            pnl.Controls.Add(new Label { Text = "Tanı:", Location = new Point(10, 53), AutoSize = true });
            txtTani = new TextBox { Location = new Point(80, 50), Size = new Size(200, 28) }; pnl.Controls.Add(txtTani);
            pnl.Controls.Add(new Label { Text = "Tedavi:", Location = new Point(300, 53), AutoSize = true });
            txtTedavi = new TextBox { Location = new Point(360, 50), Size = new Size(200, 28) }; pnl.Controls.Add(txtTedavi);
            pnl.Controls.Add(new Label { Text = "Hizmet:", Location = new Point(580, 53), AutoSize = true });
            cmbHizmet = new ComboBox { Location = new Point(640, 50), Size = new Size(150, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbHizmet);

            pnl.Controls.Add(new Label { Text = "Reçete:", Location = new Point(10, 93), AutoSize = true });
            txtRecete = new TextBox { Location = new Point(80, 90), Size = new Size(250, 28) }; pnl.Controls.Add(txtRecete);
            pnl.Controls.Add(new Label { Text = "Not:", Location = new Point(350, 93), AutoSize = true });
            txtNotlar = new TextBox { Location = new Point(400, 90), Size = new Size(200, 28) }; pnl.Controls.Add(txtNotlar);

            var btnE = Btn("Ekle", Color.FromArgb(46, 204, 113), new Point(10, 125)); btnE.Click += (s, e) => Ekle(); pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(120, 125)); btnG.Click += (s, e) => Guncelle(); pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(230, 125)); btnS.Click += (s, e) => Sil(); pnl.Controls.Add(btnS);

            // HayvanSahibi: CRUD butonlarını gizle
            if (Oturum.HayvanSahibiMi)
            {
                btnE.Visible = false;
                btnG.Visible = false;
                btnS.Visible = false;
            }

            dgv = DgvOlustur(new Point(20, 225), new Size(1100, 370));
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["TedaviID"].Value);
                cmbHayvan.SelectedValue = Convert.ToInt32(r.Cells["HayvanID"].Value); cmbVeteriner.SelectedValue = Convert.ToInt32(r.Cells["VeterinerID"].Value);
                dtpTarih.Value = Convert.ToDateTime(r.Cells["TedaviTarihi"].Value); txtTani.Text = r.Cells["Tani"].Value?.ToString();
                txtTedavi.Text = r.Cells["UygulananTedavi"].Value?.ToString(); txtRecete.Text = r.Cells["Recete"].Value?.ToString(); txtNotlar.Text = r.Cells["Notlar"].Value?.ToString();
                if (r.Cells["HizmetID"].Value != DBNull.Value) cmbHizmet.SelectedValue = Convert.ToInt32(r.Cells["HizmetID"].Value); };
            Controls.Add(dgv);

            this.Load += (s, e) => { try { cmbHayvan.DisplayMember = "HayvanAdi"; cmbHayvan.ValueMember = "HayvanID";
                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                    cmbHayvan.DataSource = _hayvanBll.SahipHayvanlariniListele(Oturum.SahipID);
                else
                    cmbHayvan.DataSource = _hayvanBll.TumunuListele();
                cmbVeteriner.DisplayMember = "TamAd"; cmbVeteriner.ValueMember = "KullaniciID"; cmbVeteriner.DataSource = _kullaniciBll.RoleGoreListele("Veteriner");
                cmbHizmet.DisplayMember = "HizmetAdi"; cmbHizmet.ValueMember = "HizmetID"; cmbHizmet.DataSource = _hizmetBll.TumunuListele(); } catch { } Listele(); };

            this.ResumeLayout(false);
        }

        private Tedavi FormToEntity() => new Tedavi { TedaviID = seciliId, HayvanID = (int)(cmbHayvan.SelectedValue ?? 0), VeterinerID = (int)(cmbVeteriner.SelectedValue ?? 0),
            TedaviTarihi = dtpTarih.Value, Tani = txtTani.Text.Trim(), UygulananTedavi = txtTedavi.Text.Trim(), Recete = txtRecete.Text.Trim(), Notlar = txtNotlar.Text.Trim(),
            HizmetID = cmbHizmet.SelectedValue != null ? (int?)cmbHizmet.SelectedValue : null };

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
        private void Ekle() { try { _bll.Ekle(FormToEntity(), Oturum.KullaniciID); MessageBox.Show("Tedavi eklendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Guncelle() { if (seciliId == 0) return; try { _bll.Guncelle(FormToEntity(), Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Sil() { if (seciliId == 0) return; if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }

        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(105, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}






