using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace VeterinerKlinik.UI
{
    public static class UIHelper
    {
        public static void ArkaPlanUygula(Form form)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "arkaplan.png");
                if (File.Exists(path))
                {
                    form.BackgroundImage = Image.FromFile(path);
                    form.BackgroundImageLayout = ImageLayout.Tile;
                    form.BackColor = Color.White; // fallback
                }
            }
            catch { }

            form.Load += (s, e) => {
                var grids = FindControls<DataGridView>(form);
                foreach(var dgv in grids) {
                    dgv.DataBindingComplete += (sender, args) => GridKolonlariDuzenle(dgv);
                    GridKolonlariDuzenle(dgv); // İlk açılışta veriler doluysa
                }
            };
        }

        private static List<T> FindControls<T>(Control container) where T : Control
        {
            var list = new List<T>();
            foreach (Control c in container.Controls)
            {
                if (c is T t) list.Add(t);
                if (c.HasChildren) list.AddRange(FindControls<T>(c));
            }
            return list;
        }

        public static void GridKolonlariDuzenle(DataGridView dgv)
        {
            var sozluk = new Dictionary<string, string>
            {
                {"KullaniciAdi", "Kullanıcı Adı"},
                {"Sifre", "Şifre"},
                {"Email", "E-Posta"},
                {"HayvanAdi", "Hayvan Adı"},
                {"Tur", "Tür"},
                {"DogumTarihi", "Doğum Tarihi"},
                {"ChipNumarasi", "Çip Numarası"},
                {"SahipID", "Sahip ID"},
                {"HayvanID", "Hayvan ID"},
                {"KullaniciID", "Kullanıcı ID"},
                {"OdemeID", "Ödeme ID"},
                {"AsiID", "Aşı ID"},
                {"TedaviID", "Tedavi ID"},
                {"RandevuID", "Randevu ID"},
                {"RandevuTarihi", "Randevu Tarihi"},
                {"LogID", "Log ID"},
                {"UygulamaTarihi", "Uygulama Tarihi"},
                {"AsiAdi", "Aşı Adı"},
                {"GecerlilikTarihi", "Geçerlilik Tarihi"},
                {"UygulayanVeteriner", "Uygulayan Veteriner"},
                {"TedaviTarihi", "Tedavi Tarihi"},
                {"Tani", "Tanı"},
                {"UygulananTedavi", "Uygulanan Tedavi"},
                {"Ilaclar", "İlaçlar"},
                {"OdemeTarihi", "Ödeme Tarihi"},
                {"OdemeTuru", "Ödeme Türü"},
                {"TCKimlik", "TC Kimlik"},
                {"Aciklama", "Açıklama"}
            };

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (sozluk.ContainsKey(col.Name))
                    col.HeaderText = sozluk[col.Name];
            }
        }
    }
}
