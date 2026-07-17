using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using VeterinerKlinik.Business;
using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Rol tabanlı giriş ekranı.
    /// Kullanıcı adı ve şifreyi kontrol eder, role göre ana ekranı açar.
    /// </summary>
    public partial class FrmGiris : Form
    {
        private readonly KullaniciBLL _kullaniciBll = new();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public FrmGiris()
        {
            InitializeComponent();
            UIHelper.ArkaPlanUygula(this);
        }

        private void Frm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Giriş butonuna tıklandığında çalışır.
        /// İş mantığı katmanındaki kontroller üzerinden doğrulama yapılır.
        /// </summary>
        private void btnGiris_Click(object? sender, EventArgs e)
        {
            try
            {
                lblHata.Text = "";

                // İş mantığı katmanından giriş kontrolü
                Kullanici kullanici = _kullaniciBll.GirisYap(
                    txtKullaniciAdi.Text.Trim(),
                    txtSifre.Text
                );

                // Oturum bilgisini kaydet
                Oturum.AktifKullanici = kullanici;

                // HayvanSahibi ise, email eşleştirmesiyle SahipID'yi bul
                if (Oturum.HayvanSahibiMi && !string.IsNullOrWhiteSpace(kullanici.Email))
                {
                    var sahipBll = new VeterinerKlinik.Business.SahipBLL();
                    var sahip = sahipBll.GetirByEmail(kullanici.Email);
                    Oturum.SahipID = sahip?.SahipID ?? 0;
                }

                // Ana ekranı aç
                FrmAnaEkran anaEkran = new FrmAnaEkran();
                anaEkran.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                lblHata.Text = ex.Message;
            }
        }
    }
}





