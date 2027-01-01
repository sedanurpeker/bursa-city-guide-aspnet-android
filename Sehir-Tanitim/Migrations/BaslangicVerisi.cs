using System.Linq;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim.Migrations
{
    /// <summary>
    /// Boş tabloları başlangıç içeriğiyle doldurur. Dolu tablolara dokunmaz.
    /// Nüfus: TÜİK, Adrese Dayalı Nüfus Kayıt Sistemi 2023-2025. Yüzölçümü: Harita Genel Müdürlüğü, göller hariç.
    /// </summary>
    internal static class BaslangicVerisi
    {
        public static void Ekle(BursaContext db)
        {
            if (!db.Sliders.Any())
            {
                db.Sliders.Add(new Slider { FotoUrl = "~/Content/images/cumalikizik.jpg" });
                db.Sliders.Add(new Slider { FotoUrl = "~/Content/images/uludag.jpg" });
                db.Sliders.Add(new Slider { FotoUrl = "~/Content/images/ulu-cami.jpg" });
            }

            if (!db.Introductions.Any())
            {
                db.Introductions.Add(new Introduction
                {
                    Description = "Bursa, Uludağ'ın kuzey eteklerinde kurulu, Türkiye'nin en kalabalık dördüncü şehridir. 1326'da Osmanlı Beyliği'ne katıldı ve devletin ilk büyük başkenti oldu. Bu dönemden kalan camiler, türbeler ve hanlar şehir merkezinde hâlâ kullanılıyor.\n\nŞehir yüzyıllar boyunca ipek ticaretiyle tanındı. Bugün otomotiv ve tekstil sanayisiyle öne çıkıyor. Uludağ'daki kayak merkezi, Mudanya ve Gemlik sahilleri ile İznik Gölü aynı il sınırları içindedir.\n\nBursa'nın hanlar bölgesi, sultan külliyeleri ve Cumalıkızık köyü 2014'te UNESCO Dünya Mirası Listesi'ne alındı. İskender kebap, kestane şekeri ve İnegöl köfte şehrin en bilinen lezzetleridir."
                });
            }

            if (!db.TouristPlaces.Any())
            {
                YerEkle(db, "Ulu Cami", "ulu-cami",
                    "Yıldırım Bayezid tarafından 1396-1400 yılları arasında yaptırıldı. Yirmi kubbesi, içindeki şadırvanı ve duvarlarını süsleyen hat yazılarıyla erken Osmanlı mimarisinin en önemli örneklerindendir. Tarihi çarşının hemen yanındadır, yürüyerek gezmeye buradan başlanabilir.");
                YerEkle(db, "Yeşil Türbe", "yesil-turbe",
                    "Çelebi Sultan Mehmed için 1421'de tamamlandı. Sekizgen yapısı, turkuaz çinileri ve çini kaplı sandukasıyla Bursa'nın simgelerinden biridir. Yeşil Cami ile aynı külliyede yer alır.");
                YerEkle(db, "Cumalıkızık", "cumalikizik",
                    "Uludağ'ın eteklerindeki bu köy, taş döşeli dar sokakları ve ahşap evleriyle Osmanlı kırsal yaşamını bugüne taşıyor. 2014'te Bursa'nın hanlar bölgesi ve sultan külliyeleriyle birlikte UNESCO Dünya Mirası Listesi'ne girdi.");
                YerEkle(db, "Uludağ", "uludag",
                    "2.543 metrelik zirvesiyle Marmara Bölgesi'nin en yüksek dağıdır. Kışın kayak merkezi, yazın kamp ve yürüyüş alanı olarak kullanılır. Şehir merkezinden teleferikle çıkılabilir.");
                YerEkle(db, "Koza Han", "koza-han",
                    "II. Bayezid tarafından 1491'de yaptırıldı. Yüzyıllarca ipek kozası ticaretinin merkezi oldu. Bugün avlusundaki ağaçların altında çay içilebilir, üst katındaki dükkânlardan ipek ürünleri alınabilir.");
                YerEkle(db, "İznik Gölü", "iznik-golu",
                    "Türkiye'nin beşinci büyük gölüdür. Kıyısındaki İznik, antik adıyla Nikaia, surları ve çinileriyle tanınır. Göl kıyısı yürüyüş yapmak ve gün batımını izlemek için sevilen bir duraktır.");
            }

            if (!db.Populations.Any())
            {
                db.Populations.Add(new Population { Yil = 2023, NufusSayisi = 3214571, KadinSayisi = 1608630, ErkekSayisi = 1605941 });
                db.Populations.Add(new Population { Yil = 2024, NufusSayisi = 3238618, KadinSayisi = 1621677, ErkekSayisi = 1616941 });
                db.Populations.Add(new Population { Yil = 2025, NufusSayisi = 3263011, KadinSayisi = 1634799, ErkekSayisi = 1628212 });
            }

            if (!db.Districts.Any())
            {
                db.Districts.Add(new District { Ad = "Osmangazi", Nufus = 886111, YuzOlcumu = 621 });
                db.Districts.Add(new District { Ad = "Yıldırım", Nufus = 654589, YuzOlcumu = 110 });
                db.Districts.Add(new District { Ad = "Nilüfer", Nufus = 578059, YuzOlcumu = 552 });
                db.Districts.Add(new District { Ad = "İnegöl", Nufus = 306004, YuzOlcumu = 1118 });
                db.Districts.Add(new District { Ad = "Gemlik", Nufus = 124400, YuzOlcumu = 401 });
                db.Districts.Add(new District { Ad = "Mudanya", Nufus = 112225, YuzOlcumu = 369 });
                db.Districts.Add(new District { Ad = "Gürsu", Nufus = 105799, YuzOlcumu = 106 });
                db.Districts.Add(new District { Ad = "Mustafakemalpaşa", Nufus = 103652, YuzOlcumu = 1641 });
                db.Districts.Add(new District { Ad = "Karacabey", Nufus = 86543, YuzOlcumu = 1158 });
                db.Districts.Add(new District { Ad = "Orhangazi", Nufus = 81997, YuzOlcumu = 506 });
                db.Districts.Add(new District { Ad = "Kestel", Nufus = 77374, YuzOlcumu = 396 });
                db.Districts.Add(new District { Ad = "Yenişehir", Nufus = 55609, YuzOlcumu = 720 });
                db.Districts.Add(new District { Ad = "İznik", Nufus = 45510, YuzOlcumu = 753 });
                db.Districts.Add(new District { Ad = "Orhaneli", Nufus = 18963, YuzOlcumu = 838 });
                db.Districts.Add(new District { Ad = "Keles", Nufus = 10939, YuzOlcumu = 617 });
                db.Districts.Add(new District { Ad = "Büyükorhan", Nufus = 9148, YuzOlcumu = 505 });
                db.Districts.Add(new District { Ad = "Harmancık", Nufus = 6089, YuzOlcumu = 400 });
            }

            db.SaveChanges();
        }

        private static void YerEkle(BursaContext db, string ad, string gorsel, string aciklama)
        {
            db.TouristPlaces.Add(new TouristPlace
            {
                Ad = ad,
                Aciklama = aciklama,
                GorselUrl = "~/Content/images/" + gorsel + ".jpg"
            });
        }
    }
}
