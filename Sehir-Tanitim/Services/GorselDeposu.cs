using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;

namespace Sehir_Tanitim.Services
{
    /// <summary>Admin panelinden yüklenen görselleri Content/uploads klasöründe saklar.</summary>
    public static class GorselDeposu
    {
        private const string Klasor = "~/Content/uploads/";

        private const int EnFazlaBoyut = 5 * 1024 * 1024;

        public static bool DosyaVar(HttpPostedFileBase dosya)
        {
            return dosya != null && dosya.ContentLength > 0;
        }

        /// <summary>Görseli kaydeder ve adresini döndürür. Dosya uygun değilse null döner, hata mesajı verir.</summary>
        public static string Kaydet(HttpPostedFileBase dosya, out string hata)
        {
            hata = null;
            if (dosya.ContentLength > EnFazlaBoyut)
            {
                hata = "Görsel en fazla 5 MB olabilir.";
                return null;
            }

            byte[] icerik;
            using (var bellek = new MemoryStream())
            {
                dosya.InputStream.CopyTo(bellek);
                icerik = bellek.ToArray();
            }

            string uzanti = UzantiBul(icerik);
            if (uzanti == null)
            {
                hata = "Yalnızca JPG, PNG veya WebP görseli yükleyebilirsiniz.";
                return null;
            }

            string adres = Klasor + Guid.NewGuid().ToString("N") + uzanti;
            Directory.CreateDirectory(HostingEnvironment.MapPath(Klasor));
            File.WriteAllBytes(HostingEnvironment.MapPath(adres), icerik);
            return adres;
        }

        /// <summary>Yalnızca panelden yüklenmiş dosyaları siler; bağlantılara ve hazır görsellere dokunmaz.</summary>
        public static void Sil(string adres)
        {
            if (string.IsNullOrEmpty(adres) || !adres.StartsWith(Klasor, StringComparison.Ordinal))
            {
                return;
            }

            string yol = HostingEnvironment.MapPath(Klasor + Path.GetFileName(adres));
            if (File.Exists(yol))
            {
                File.Delete(yol);
            }
        }

        // Dosya adına güvenmez, türü dosyanın ilk baytlarından belirler.
        private static string UzantiBul(byte[] b)
        {
            if (BununlaBaslar(b, 0, 0xFF, 0xD8, 0xFF))
            {
                return ".jpg";
            }
            if (BununlaBaslar(b, 0, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A))
            {
                return ".png";
            }
            if (BununlaBaslar(b, 0, 0x52, 0x49, 0x46, 0x46) && BununlaBaslar(b, 8, 0x57, 0x45, 0x42, 0x50))
            {
                return ".webp";
            }
            return null;
        }

        private static bool BununlaBaslar(byte[] b, int konum, params byte[] imza)
        {
            return b.Length >= konum + imza.Length && b.Skip(konum).Take(imza.Length).SequenceEqual(imza);
        }
    }
}
