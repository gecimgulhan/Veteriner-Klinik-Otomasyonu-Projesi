using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Sahip yönetim ekranı.
    /// </summary>
    public partial class FrmSahipler : Form
    {
        private readonly SahipBLL _bll = new();
        private DataGridView dgv = null!;
        private TextBox txtAd = null!, txtSoyad = null!, txtTelefon = null!, txtEmail = null!, txtAdres = null!, txtArama = null!;
        private int seciliId = 0;

        public FrmSahipler()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Sahip Yönetimi";

            var lbl = new Label { Text = "👤 Sahip Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true };
            Controls.Add(lbl);

            txtArama = new TextBox { Location = new Point(20, 55), Size = new Size(300, 30), Font = new Font("Segoe UI", 10F),
                PlaceholderText = "🔍 Ad, soyad veya telefon ile ara..." };
            txtArama.TextChanged += (s, e) => Listele();
            Controls.Add(txtArama);

            var pnl = new Panel { Location = new Point(20, 95), Size = new Size(1000, 130), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "Ad:", Location = new Point(10, 13), AutoSize = true });
            txtAd = new TextBox { Location = new Point(70, 10), Size = new Size(150, 28) }; pnl.Controls.Add(txtAd);
            pnl.Controls.Add(new Label { Text = "Soyad:", Location = new Point(240, 13), AutoSize = true });
            txtSoyad = new TextBox { Location = new Point(300, 10), Size = new Size(150, 28) }; pnl.Controls.Add(txtSoyad);
            pnl.Controls.Add(new Label { Text = "Telefon:", Location = new Point(470, 13), AutoSize = true });
            txtTelefon = new TextBox { Location = new Point(540, 10), Size = new Size(150, 28) }; pnl.Controls.Add(txtTelefon);

            pnl.Controls.Add(new Label { Text = "Email:", Location = new Point(10, 53), AutoSize = true });
            txtEmail = new TextBox { Location = new Point(70, 50), Size = new Size(200, 28) }; pnl.Controls.Add(txtEmail);
            pnl.Controls.Add(new Label { Text = "Adres:", Location = new Point(290, 53), AutoSize = true });
            txtAdres = new TextBox { Location = new Point(350, 50), Size = new Size(340, 28) }; pnl.Controls.Add(txtAdres);

            int bx = 10;
            var btnE = Btn("Ekle", Color.FromArgb(46, 204, 113), new Point(bx, 90)); btnE.Click += (s, e) => Ekle(); pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(bx + 120, 90)); btnG.Click += (s, e) => Guncelle(); pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(bx + 240, 90)); btnS.Click += (s, e) => Sil(); pnl.Controls.Add(btnS);
            var btnT = Btn("Temizle", Color.FromArgb(149, 165, 166), new Point(bx + 360, 90)); btnT.Click += (s, e) => Temizle(); pnl.Controls.Add(btnT);

            dgv = DgvOlustur(new Point(20, 235), new Size(1000, 380));
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["SahipID"].Value);
                txtAd.Text = r.Cells["Ad"].Value?.ToString(); txtSoyad.Text = r.Cells["Soyad"].Value?.ToString();
                txtTelefon.Text = r.Cells["Telefon"].Value?.ToString(); txtEmail.Text = r.Cells["Email"].Value?.ToString();
                txtAdres.Text = r.Cells["Adres"].Value?.ToString(); };
            Controls.Add(dgv);

            if (Oturum.HayvanSahibiMi)
            {
                btnE.Visible = false; btnG.Visible = false; btnS.Visible = false; btnT.Visible = false;
                txtArama.Visible = false;
                txtAd.ReadOnly = true; txtSoyad.ReadOnly = true; txtTelefon.ReadOnly = true;
                txtEmail.ReadOnly = true; txtAdres.ReadOnly = true;
            }

            this.Load += (s, e) => Listele();
            this.ResumeLayout(false);
        }

        private void Listele()
        {
            try
            {
                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                {
                    var sahip = _bll.GetirById(Oturum.SahipID);
                    dgv.DataSource = sahip != null ? new List<Sahip> { sahip } : new List<Sahip>();
                }
                else
                {
                    dgv.DataSource = string.IsNullOrWhiteSpace(txtArama.Text) ? _bll.TumunuListele() : _bll.Ara(txtArama.Text);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Ekle() { try { _bll.Ekle(new Sahip { Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(), Telefon = txtTelefon.Text.Trim(), Email = txtEmail.Text.Trim(), Adres = txtAdres.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Eklendi!"); Temizle(); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Guncelle() { if (seciliId == 0) { MessageBox.Show("Kayıt seçin!"); return; } try { _bll.Guncelle(new Sahip { SahipID = seciliId, Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(), Telefon = txtTelefon.Text.Trim(), Email = txtEmail.Text.Trim(), Adres = txtAdres.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Temizle(); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Sil() { if (seciliId == 0) { MessageBox.Show("Kayıt seçin!"); return; } if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); Temizle(); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }
        private void Temizle() { seciliId = 0; txtAd.Clear(); txtSoyad.Clear(); txtTelefon.Clear(); txtEmail.Clear(); txtAdres.Clear(); }

        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(110, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

