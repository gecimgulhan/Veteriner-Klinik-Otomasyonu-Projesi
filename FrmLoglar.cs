using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VeterinerKlinik.DataAccess;
using VeterinerKlinik.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Log görüntüleme ekranı (Yönetici ve Veteriner).
    /// PDF çıktısı alabilme özelliği mevcuttur.
    /// </summary>
    public partial class FrmLoglar : Form
    {
        private readonly LogDAL _dal = new();
        private DataGridView dgv = null!;
        private DateTimePicker dtpBaslangic = null!, dtpBitis = null!;
        private ComboBox cmbIslemTipi = null!;
        private List<Log> _aktifLoglar = new();

        public FrmLoglar()
        {
            InitializeComponent(); InitUI();
        }

        private void InitUI()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 243, 247);
            this.Text = "Sistem Logları";

            // QuestPDF Community License
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            // ---- Başlık ----
            Controls.Add(new Label
            {
                Text = "📋 Sistem Logları",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 42, 86),
                Location = new Point(20, 10),
                AutoSize = true
            });

            // ---- Filtre Paneli ----
            var pnlFiltre = new Panel
            {
                Location = new Point(20, 45),
                Size = new Size(1100, 45),
                BackColor = Color.White
            };
            pnlFiltre.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(220, 225, 230), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlFiltre.Width - 1, pnlFiltre.Height - 1);
            };
            Controls.Add(pnlFiltre);

            pnlFiltre.Controls.Add(new Label { Text = "Başlangıç:", Location = new Point(10, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80, 80, 80) });
            dtpBaslangic = new DateTimePicker { Location = new Point(90, 9), Size = new Size(140, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            pnlFiltre.Controls.Add(dtpBaslangic);

            pnlFiltre.Controls.Add(new Label { Text = "Bitiş:", Location = new Point(245, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80, 80, 80) });
            dtpBitis = new DateTimePicker { Location = new Point(290, 9), Size = new Size(140, 28), Format = DateTimePickerFormat.Short };
            pnlFiltre.Controls.Add(dtpBitis);

            pnlFiltre.Controls.Add(new Label { Text = "İşlem:", Location = new Point(445, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80, 80, 80) });
            cmbIslemTipi = new ComboBox
            {
                Location = new Point(495, 9),
                Size = new Size(130, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            cmbIslemTipi.Items.AddRange(new object[] { "Tümü", "Giriş", "Ekleme", "Güncelleme", "Silme" });
            cmbIslemTipi.SelectedIndex = 0;
            pnlFiltre.Controls.Add(cmbIslemTipi);

            var btnFiltre = StilliButon("🔍 Filtrele", Color.FromArgb(52, 152, 219), new Point(640, 7), new Size(110, 32));
            btnFiltre.Click += (s, e) => FiltreUygula();
            pnlFiltre.Controls.Add(btnFiltre);

            var btnTum = StilliButon("Tümünü Göster", Color.FromArgb(149, 165, 166), new Point(758, 7), new Size(130, 32));
            btnTum.Click += (s, e) => Listele();
            pnlFiltre.Controls.Add(btnTum);

            var btnPdf = StilliButon("📄 PDF İndir", Color.FromArgb(231, 76, 60), new Point(896, 7), new Size(120, 32));
            btnPdf.Click += (s, e) => PdfOlustur();
            pnlFiltre.Controls.Add(btnPdf);

            var lblBilgi = new Label
            {
                Name = "lblKayitSayisi",
                Text = "",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 120, 120),
                Location = new Point(20, 95),
                AutoSize = true
            };
            Controls.Add(lblBilgi);

            dgv = DgvOlustur(new Point(20, 115), new Size(1100, 480));
            Controls.Add(dgv);

            this.Load += (s, e) => Listele();
            this.ResumeLayout(false);
        }

        /// <summary>
        /// Tüm logları listeleyerek DataGridView'a bağlar.
        /// </summary>
        private void Listele()
        {
            try
            {
                _aktifLoglar = _dal.TumunuListele();
                dgv.DataSource = _aktifLoglar;
                KayitSayisiGuncelle();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        /// <summary>
        /// Tarih ve işlem tipi filtresine göre logları listeler.
        /// </summary>
        private void FiltreUygula()
        {
            try
            {
                _aktifLoglar = _dal.TarihAraligindaListele(dtpBaslangic.Value, dtpBitis.Value.AddDays(1));

                // İşlem tipi filtreleme
                string islemTipi = cmbIslemTipi.Text;
                if (islemTipi != "Tümü")
                {
                    _aktifLoglar = _aktifLoglar.FindAll(l => l.IslemTipi.Equals(islemTipi, StringComparison.OrdinalIgnoreCase));
                }

                dgv.DataSource = _aktifLoglar;
                KayitSayisiGuncelle();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        /// <summary>
        /// Kayıt sayısını bilgi etiketinde gösterir.
        /// </summary>
        private void KayitSayisiGuncelle()
        {
            var lbl = Controls.Find("lblKayitSayisi", false);
            if (lbl.Length > 0)
                lbl[0].Text = $"Toplam {_aktifLoglar.Count} kayıt listeleniyor.";
        }

        /// <summary>
        /// Aktif logları PDF olarak dışa aktarır.
        /// QuestPDF kütüphanesi kullanılarak profesyonel görünümlü tablo oluşturulur.
        /// </summary>
        private void PdfOlustur()
        {
            if (_aktifLoglar == null || _aktifLoglar.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak log kaydı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası|*.pdf",
                Title = "Log Raporunu Kaydet",
                FileName = $"SistemLoglari_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var loglar = _aktifLoglar;
                string kullaniciAdi = Oturum.AktifKullanici?.TamAd ?? "Sistem";
                string raporTarihi = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(9));

                        // Üst Bilgi
                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text("Sempati KYS - Veteriner Klinik Yönetim Sistemi")
                                        .FontSize(16).Bold().FontColor(Colors.Blue.Darken3);
                                    c.Item().Text("Sistem Log Raporu")
                                        .FontSize(12).FontColor(Colors.Grey.Darken1);
                                });

                                row.ConstantItem(200).AlignRight().Column(c =>
                                {
                                    c.Item().Text($"Rapor Tarihi: {raporTarihi}")
                                        .FontSize(8).FontColor(Colors.Grey.Medium);
                                    c.Item().Text($"Oluşturan: {kullaniciAdi}")
                                        .FontSize(8).FontColor(Colors.Grey.Medium);
                                    c.Item().Text($"Toplam Kayıt: {loglar.Count}")
                                        .FontSize(8).FontColor(Colors.Grey.Medium);
                                });
                            });

                            col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Blue.Darken3);
                        });

                        // İçerik - Log Tablosu
                        page.Content().PaddingVertical(10).Table(table =>
                        {
                            // Kolon genişlikleri
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);   // #
                                columns.ConstantColumn(55);   // Log ID
                                columns.ConstantColumn(110);  // Tarih
                                columns.ConstantColumn(90);   // Kullanıcı
                                columns.ConstantColumn(75);   // İşlem Tipi
                                columns.ConstantColumn(80);   // Tablo
                                columns.RelativeColumn();     // Açıklama
                                columns.ConstantColumn(100);  // IP Adresi
                            });

                            // Tablo Başlıkları
                            table.Header(header =>
                            {
                                string[] basliklar = { "#", "Log ID", "Tarih", "Kullanıcı", "İşlem", "Tablo", "Açıklama", "IP Adresi" };
                                foreach (var baslik in basliklar)
                                {
                                    header.Cell().Background(Colors.Blue.Darken3)
                                        .Padding(5)
                                        .Text(baslik).FontColor(Colors.White).Bold().FontSize(8);
                                }
                            });

                            // Veri Satırları
                            for (int i = 0; i < loglar.Count; i++)
                            {
                                var log = loglar[i];
                                var bgColor = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                                // İşlem tipine göre renklendirme
                                var islemRenk = log.IslemTipi.ToLower() switch
                                {
                                    "silme" => Colors.Red.Lighten4,
                                    "ekleme" => Colors.Green.Lighten4,
                                    "güncelleme" => Colors.Orange.Lighten4,
                                    "giriş" => Colors.Blue.Lighten4,
                                    _ => bgColor
                                };

                                table.Cell().Background(bgColor).Padding(4).Text((i + 1).ToString()).FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.LogID.ToString()).FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.IslemTarihi.ToString("dd.MM.yyyy HH:mm")).FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.KullaniciAdi).FontSize(7);
                                table.Cell().Background(islemRenk).Padding(4).Text(log.IslemTipi).Bold().FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.TabloAdi).FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.Aciklama).FontSize(7);
                                table.Cell().Background(bgColor).Padding(4).Text(log.IpAdresi).FontSize(7);
                            }
                        });

                        // Alt Bilgi
                        page.Footer().AlignCenter().Text(text =>
                        {
                            text.Span("Sempati KYS © ").FontSize(7).FontColor(Colors.Grey.Medium);
                            text.Span(DateTime.Now.Year.ToString()).FontSize(7).FontColor(Colors.Grey.Medium);
                            text.Span("  |  Sayfa ").FontSize(7).FontColor(Colors.Grey.Medium);
                            text.CurrentPageNumber().FontSize(7).FontColor(Colors.Grey.Medium);
                            text.Span(" / ").FontSize(7).FontColor(Colors.Grey.Medium);
                            text.TotalPages().FontSize(7).FontColor(Colors.Grey.Medium);
                        });
                    });
                }).GeneratePdf(sfd.FileName);

                var result = MessageBox.Show(
                    $"PDF başarıyla oluşturuldu!\n\n📁 {sfd.FileName}\n\nDosyayı açmak ister misiniz?",
                    "PDF Oluşturuldu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"PDF oluşturulurken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Stillendirilmiş buton oluşturur.
        /// </summary>
        private Button StilliButon(string text, System.Drawing.Color bgColor, Point location, System.Drawing.Size size)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = location,
                Size = size,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            // Hover efekti
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Dark(bgColor, 0.1f);
            btn.MouseLeave += (s, e) => btn.BackColor = bgColor;

            return btn;
        }

        /// <summary>
        /// Stillendirilmiş DataGridView oluşturur.
        /// </summary>
        private DataGridView DgvOlustur(Point p, System.Drawing.Size s)
        {
            var d = new DataGridView
            {
                Location = p,
                Size = s,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                Font = new Font("Segoe UI", 9F),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(25, 42, 86);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            d.EnableHeadersVisualStyles = false;
            d.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            d.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            d.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Satır renklendirme (İşlem tipine göre)
            d.CellFormatting += (s, e) =>
            {
                if (d.Columns.Contains("IslemTipi") && e.ColumnIndex == d.Columns["IslemTipi"]!.Index && e.Value != null)
                {
                    if (e.CellStyle != null)
                    {
                        string islem = e.Value.ToString()!.ToLower();
                        switch (islem)
                        {
                            case "silme":
                                e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                break;
                            case "ekleme":
                                e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                break;
                            case "güncelleme":
                                e.CellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                break;
                            case "giriş":
                                e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                break;
                        }
                    }
                }
            };

            return d;
        }
    }
}

