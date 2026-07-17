using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Kullanıcı yönetim ekranı (Sadece Yönetici erişebilir).
    /// </summary>
    public partial class FrmKullanicilar : Form
    {
        private readonly KullaniciBLL _bll = new();
        private DataGridView dgv = null!;
        private TextBox txtKullaniciAdi = null!, txtSifre = null!, txtAd = null!, txtSoyad = null!, txtEmail = null!;
        private ComboBox cmbRol = null!;
        private int seciliId = 0;

        public FrmKullanicilar()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Kullanıcı Yönetimi";

            Controls.Add(new Label { Text = "👥 Kullanıcı Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var pnl = new Panel { Location = new Point(20, 55), Size = new Size(1050, 130), BackColor = Color.White };
            Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "Kullanıcı Adı:", Location = new Point(10, 13), AutoSize = true });
            txtKullaniciAdi = new TextBox { Location = new Point(120, 10), Size = new Size(150, 28) }; pnl.Controls.Add(txtKullaniciAdi);
            pnl.Controls.Add(new Label { Text = "Şifre:", Location = new Point(290, 13), AutoSize = true });
            txtSifre = new TextBox { Location = new Point(340, 10), Size = new Size(130, 28) }; pnl.Controls.Add(txtSifre);
            pnl.Controls.Add(new Label { Text = "Rol:", Location = new Point(490, 13), AutoSize = true });
            cmbRol = new ComboBox { Location = new Point(530, 10), Size = new Size(150, 28), DropDownStyle = ComboBoxStyle.DropDownList }; pnl.Controls.Add(cmbRol);
            cmbRol.Items.AddRange(new object[] { "Yönetici", "Veteriner", "HayvanSahibi" });

            pnl.Controls.Add(new Label { Text = "Ad:", Location = new Point(10, 53), AutoSize = true });
            txtAd = new TextBox { Location = new Point(40, 50), Size = new Size(140, 28) }; pnl.Controls.Add(txtAd);
            pnl.Controls.Add(new Label { Text = "Soyad:", Location = new Point(200, 53), AutoSize = true });
            txtSoyad = new TextBox { Location = new Point(260, 50), Size = new Size(140, 28) }; pnl.Controls.Add(txtSoyad);
            pnl.Controls.Add(new Label { Text = "Email:", Location = new Point(420, 53), AutoSize = true });
            txtEmail = new TextBox { Location = new Point(470, 50), Size = new Size(200, 28) }; pnl.Controls.Add(txtEmail);

            var btnE = Btn("Ekle", Color.FromArgb(46, 204, 113), new Point(10, 93)); btnE.Click += (s, e) => Ekle(); pnl.Controls.Add(btnE);
            var btnG = Btn("Güncelle", Color.FromArgb(52, 152, 219), new Point(120, 93)); btnG.Click += (s, e) => Guncelle(); pnl.Controls.Add(btnG);
            var btnS = Btn("Sil", Color.FromArgb(231, 76, 60), new Point(230, 93)); btnS.Click += (s, e) => Sil(); pnl.Controls.Add(btnS);

            dgv = DgvOlustur(new Point(20, 195), new Size(1050, 400));
            dgv.CellClick += (s, e) => { if (e.RowIndex < 0) return; var r = dgv.Rows[e.RowIndex]; seciliId = Convert.ToInt32(r.Cells["KullaniciID"].Value);
                txtKullaniciAdi.Text = r.Cells["KullaniciAdi"].Value?.ToString(); cmbRol.Text = r.Cells["Rol"].Value?.ToString();
                txtAd.Text = r.Cells["Ad"].Value?.ToString(); txtSoyad.Text = r.Cells["Soyad"].Value?.ToString(); txtEmail.Text = r.Cells["Email"].Value?.ToString(); };
            Controls.Add(dgv);

            this.Load += (s, e) => Listele();
            this.ResumeLayout(false);
        }

        private void Listele() { try { dgv.DataSource = _bll.TumunuListele(); if (dgv.Columns.Contains("Sifre")) dgv.Columns["Sifre"].Visible = false; } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Ekle() { try { _bll.Ekle(new Kullanici { KullaniciAdi = txtKullaniciAdi.Text.Trim(), Sifre = txtSifre.Text, Rol = cmbRol.Text, Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(), Email = txtEmail.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Kullanıcı eklendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Guncelle() { if (seciliId == 0) return; try { _bll.Guncelle(new Kullanici { KullaniciID = seciliId, KullaniciAdi = txtKullaniciAdi.Text.Trim(), Rol = cmbRol.Text, Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(), Email = txtEmail.Text.Trim() }, Oturum.KullaniciID); MessageBox.Show("Güncellendi!"); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        private void Sil() { if (seciliId == 0) return; if (MessageBox.Show("Emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { _bll.Sil(seciliId, Oturum.KullaniciID); Listele(); } catch (Exception ex) { MessageBox.Show(ex.Message); } } }

        private Button Btn(string t, Color c, Point p) => new Button { Text = t, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = p, Size = new Size(105, 32), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

