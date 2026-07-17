using VeterinerKlinik.Entities;

namespace VeterinerKlinik.UI
{
    /// <summary>
    /// Oturum bilgilerini tutan statik sınıf.
    /// Giriş yapan kullanıcının bilgileri burada saklanır.
    /// </summary>
    public static class Oturum
    {
        public static Kullanici? AktifKullanici { get; set; }

        /// <summary>
        /// HayvanSahibi rolündeki kullanıcının Sahipler tablosundaki karşılığı.
        /// Giriş sırasında email eşleştirmesiyle belirlenir.
        /// </summary>
        public static int SahipID { get; set; }

        public static int KullaniciID => AktifKullanici?.KullaniciID ?? 0;
        public static string Rol => AktifKullanici?.Rol ?? "";
        public static bool YoneticiMi => Rol == "Yönetici";
        public static bool VeterinerMi => Rol == "Veteriner";
        public static bool HayvanSahibiMi => Rol == "HayvanSahibi";
    }
}




