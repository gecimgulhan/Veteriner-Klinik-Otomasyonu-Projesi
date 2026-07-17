using System;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Ödeme yönetim ekranı.
    /// </summary>
    public partial class FrmOdemeler : Form
    {
        private readonly OdemeBLL _bll = new();
        private DataGridView dgv = null!;
        private CheckBox chkSadeceBekleyen = null!;

        public FrmOdemeler()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Ödeme Yönetimi";

            bool sahipMi = Oturum.HayvanSahibiMi;
            Controls.Add(new Label { Text = sahipMi ? "💰 Ödeme Takibi" : "💰 Ödeme Yönetimi", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            chkSadeceBekleyen = new CheckBox { Text = "Sadece Bekleyen Ödemeleri Göster", Location = new Point(20, 55), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            chkSadeceBekleyen.CheckedChanged += (s, e) => Listele();
            Controls.Add(chkSadeceBekleyen);

            var btnOde = new Button { Text = "✅ Ödendi Olarak İşaretle", BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(350, 50), Size = new Size(220, 32), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnOde.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                try
                {
                    var odeme = new Odeme
                    {
                        OdemeID = Convert.ToInt32(dgv.CurrentRow.Cells["OdemeID"].Value),
                        HayvanID = Convert.ToInt32(dgv.CurrentRow.Cells["HayvanID"].Value),
                        HizmetID = dgv.CurrentRow.Cells["HizmetID"].Value == DBNull.Value ? null : (int?)Convert.ToInt32(dgv.CurrentRow.Cells["HizmetID"].Value),
                        Tutar = Convert.ToDecimal(dgv.CurrentRow.Cells["Tutar"].Value),
                        OdemeTarihi = DateTime.Now,
                        OdemeDurumu = "Ödendi",
                        OdemeTipi = "Nakit",
                        Aciklama = dgv.CurrentRow.Cells["Aciklama"].Value?.ToString() ?? ""
                    };
                    _bll.Guncelle(odeme, Oturum.KullaniciID);
                    MessageBox.Show("Ödeme alındı!"); Listele();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            Controls.Add(btnOde);

            dgv = DgvOlustur(new Point(20, 95), new Size(1100, 500));
            dgv.DataBindingComplete += (s, e) =>
            {
                if (sahipMi)
                {
                    if (dgv.Columns.Contains("OdemeID")) dgv.Columns["OdemeID"].Visible = false;
                    if (dgv.Columns.Contains("HayvanID")) dgv.Columns["HayvanID"].Visible = false;
                    if (dgv.Columns.Contains("HizmetID")) dgv.Columns["HizmetID"].Visible = false;
                }
            };
            Controls.Add(dgv);

            if (Oturum.HayvanSahibiMi) { btnOde.Visible = false; }

            this.Load += (s, e) => Listele();
            this.ResumeLayout(false);
        }

        private void Listele()
        {
            try
            {
                if (Oturum.HayvanSahibiMi && Oturum.SahipID > 0)
                    dgv.DataSource = chkSadeceBekleyen.Checked ? _bll.SahipleGoreBekleyenOdemeler(Oturum.SahipID) : _bll.SahipleGoreListele(Oturum.SahipID);
                else
                    dgv.DataSource = chkSadeceBekleyen.Checked ? _bll.BekleyenOdemeler() : _bll.TumunuListele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

