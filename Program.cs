using System;
using System.Windows.Forms;

namespace VeterinerKlinik.UI
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// Login formu ile başlatılır.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmGiris());
        }
    }
}



