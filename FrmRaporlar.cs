using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VeterinerKlinik.DataAccess;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Raporlama ekranı. SQL analiz sorgularıyla istatistikler sunar.
    /// </summary>
    public partial class FrmRaporlar : Form
    {
        private readonly RaporDAL _raporDal = new();
        private DataGridView dgv = null!;
        private Label lblRaporBaslik = null!;

        public FrmRaporlar()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Raporlar";

            Controls.Add(new Label { Text = "📈 Raporlar & İstatistikler", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(25, 42, 86), Location = new Point(20, 10), AutoSize = true });

            var btn1 = RaporBtn("En Çok Yapılan Hizmetler", Color.FromArgb(52, 152, 219), new Point(20, 55));
            btn1.Click += (s, e) => { RaporGoster("En Çok Yapılan Hizmetler", _raporDal.EnCokYapilanHizmetler()); };
            Controls.Add(btn1);

            var btn2 = RaporBtn("Aylık Gelir Raporu", Color.FromArgb(46, 204, 113), new Point(230, 55));
            btn2.Click += (s, e) => { RaporGoster("Aylık Gelir Raporu (" + DateTime.Now.Year + ")", _raporDal.AylikGelirRaporu(DateTime.Now.Year)); };
            Controls.Add(btn2);

            var btn3 = RaporBtn("Türe Göre Hayvan Dağılımı", Color.FromArgb(155, 89, 182), new Point(440, 55));
            btn3.Click += (s, e) => { RaporGoster("Türe Göre Hayvan Dağılımı", _raporDal.TureGoreHayvanDagilimi()); };
            Controls.Add(btn3);

            lblRaporBaslik = new Label { Text = "", Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(20, 105), AutoSize = true };
            Controls.Add(lblRaporBaslik);

            dgv = DgvOlustur(new Point(20, 140), new Size(1100, 450));
            Controls.Add(dgv);

            this.ResumeLayout(false);
        }

        private void RaporGoster(string baslik, DataTable dt)
        {
            try { lblRaporBaslik.Text = baslik; dgv.DataSource = dt; }
            catch (Exception ex) { MessageBox.Show($"Rapor yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private Button RaporBtn(string text, Color bg, Point loc) => new Button
        {
            Text = text, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Location = loc, Size = new Size(200, 38), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand
        };

        private DataGridView DgvOlustur(Point p, Size s) { var d = new DataGridView { Location = p, Size = s, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, AllowUserToAddRows = false, ReadOnly = true, Font = new Font("Segoe UI", 9.5F), SelectionMode = DataGridViewSelectionMode.FullRowSelect }; d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86); d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold); d.EnableHeadersVisualStyles = false; d.DefaultCellStyle.WrapMode = DataGridViewTriState.True; d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; return d; }
    }
}

