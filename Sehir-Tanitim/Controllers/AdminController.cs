using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Sehir_Tanitim.Filters;
using Sehir_Tanitim.Models.Siniflar;
using Sehir_Tanitim.Services;

namespace Sehir_Tanitim.Controllers
{
    [AuthorizeAdmin]
    public class AdminController : Controller
    {
        private readonly BursaContext c = new BursaContext();

        public ActionResult Index()
        {
            List<Slider> model = c.Sliders.ToList();
            ViewBag.ActiveMenu = "Slider";
            return View(model);
        }

        [HttpGet]
        public ActionResult YeniSlider()
        {
            ViewBag.ActiveMenu = "Slider";
            return View(new Slider());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniSlider(Slider p, HttpPostedFileBase dosya)
        {
            p.FotoUrl = GorseliHazirla(dosya, p.FotoUrl, "FotoUrl");
            if (ModelState.IsValid)
            {
                c.Sliders.Add(p);
                c.SaveChanges();
                TempData["SuccessMessage"] = "Slider başarıyla eklendi!";
                return RedirectToAction("Index");
            }
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SliderSil(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Slider slider = c.Sliders.Find(id);
            if (slider == null)
            {
                return HttpNotFound();
            }
            c.Sliders.Remove(slider);
            c.SaveChanges();
            GorselDeposu.Sil(slider.FotoUrl);
            return RedirectToAction("Index");
        }

        public ActionResult SliderDetay(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Slider slider = c.Sliders.Find(id);
            if (slider == null)
            {
                return HttpNotFound();
            }
            return View(slider);
        }

        public ActionResult SliderGuncelle(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Slider slider = c.Sliders.Find(id);
            if (slider == null)
            {
                return HttpNotFound();
            }
            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SliderGuncelle(Slider p, HttpPostedFileBase dosya)
        {
            p.FotoUrl = GorseliHazirla(dosya, p.FotoUrl, "FotoUrl");
            if (ModelState.IsValid)
            {
                Slider slider = c.Sliders.Find(p.Id);
                if (slider == null)
                {
                    return HttpNotFound();
                }
                string eskiGorsel = slider.FotoUrl;
                slider.FotoUrl = p.FotoUrl;
                c.SaveChanges();
                EskiGorseliSil(eskiGorsel, p.FotoUrl);
                TempData["SuccessMessage"] = "Slider başarıyla güncellendi!";
                return RedirectToAction("Index");
            }
            return View(p);
        }

        public ActionResult TanitimGetir()
        {
            List<Introduction> model = c.Introductions.ToList();
            ViewBag.ActiveMenu = "Tanıtım";
            return View(model);
        }

        [HttpGet]
        public ActionResult YeniIntroduction()
        {
            ViewBag.ActiveMenu = "Tanıtım";
            return View(new Introduction());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniIntroduction(Introduction p)
        {
            if (ModelState.IsValid)
            {
                c.Introductions.Add(p);
                c.SaveChanges();
                TempData["SuccessMessage"] = "Tanıtım kaydı başarıyla eklendi!";
                return RedirectToAction("TanitimGetir");
            }
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IntroductionSil(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Introduction introduction = c.Introductions.Find(id);
            if (introduction == null)
            {
                return HttpNotFound();
            }
            c.Introductions.Remove(introduction);
            c.SaveChanges();
            return RedirectToAction("TanitimGetir");
        }

        public ActionResult IntroductionDetay(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Introduction introduction = c.Introductions.Find(id);
            if (introduction == null)
            {
                return HttpNotFound();
            }
            return View(introduction);
        }

        public ActionResult IntroductionGuncelle(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Introduction introduction = c.Introductions.Find(id);
            if (introduction == null)
            {
                return HttpNotFound();
            }
            return View(introduction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IntroductionGuncelle(Introduction p)
        {
            if (ModelState.IsValid)
            {
                Introduction introduction = c.Introductions.Find(p.Id);
                if (introduction == null)
                {
                    return HttpNotFound();
                }
                introduction.Description = p.Description;
                c.SaveChanges();
                TempData["SuccessMessage"] = "Tanıtım kaydı başarıyla güncellendi!";
                return RedirectToAction("TanitimGetir");
            }
            return View(p);
        }

        public ActionResult NufusGetir()
        {
            List<Population> model = c.Populations.ToList();
            ViewBag.ActiveMenu = "Nüfus Dağılımı";
            return View(model);
        }

        [HttpGet]
        public ActionResult YeniNufus()
        {
            ViewBag.ActiveMenu = "Nüfus Dağılımı";
            return View(new Population());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniNufus(Population p)
        {
            if (ModelState.IsValid)
            {
                c.Populations.Add(p);
                c.SaveChanges();
                TempData["SuccessMessage"] = "Nüfus kaydı başarıyla eklendi!";
                return RedirectToAction("NufusGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NufusSil(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Population population = c.Populations.Find(id);
            if (population == null)
            {
                return HttpNotFound();
            }
            c.Populations.Remove(population);
            c.SaveChanges();
            TempData["SuccessMessage"] = "Nüfus kaydı başarıyla silindi!";
            return RedirectToAction("NufusGetir");
        }

        public ActionResult NufusDetay(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Population population = c.Populations.Find(id);
            if (population == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "Nüfus Dağılımı";
            return View(population);
        }

        public ActionResult NufusGuncelle(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            Population population = c.Populations.Find(id);
            if (population == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "Nüfus Dağılımı";
            return View(population);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NufusGuncelle(Population p)
        {
            if (ModelState.IsValid)
            {
                Population population = c.Populations.Find(p.Id);
                if (population == null)
                {
                    return HttpNotFound();
                }
                population.Yil = p.Yil;
                population.NufusSayisi = p.NufusSayisi;
                population.KadinSayisi = p.KadinSayisi;
                population.ErkekSayisi = p.ErkekSayisi;
                c.SaveChanges();
                TempData["SuccessMessage"] = "Nüfus kaydı başarıyla güncellendi!";
                return RedirectToAction("NufusGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        public ActionResult IlceGetir()
        {
            List<District> model = c.Districts.ToList();
            ViewBag.ActiveMenu = "İlçeler";
            return View(model);
        }

        [HttpGet]
        public ActionResult YeniIlce()
        {
            ViewBag.ActiveMenu = "İlçeler";
            return View(new District());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniIlce(District p)
        {
            if (ModelState.IsValid)
            {
                c.Districts.Add(p);
                c.SaveChanges();
                TempData["SuccessMessage"] = "İlçe kaydı başarıyla eklendi!";
                return RedirectToAction("IlceGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IlceSil(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            District district = c.Districts.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            c.Districts.Remove(district);
            c.SaveChanges();
            TempData["SuccessMessage"] = "İlçe kaydı başarıyla silindi!";
            return RedirectToAction("IlceGetir");
        }

        public ActionResult IlceDetay(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            District district = c.Districts.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "İlçeler";
            return View(district);
        }

        public ActionResult IlceGuncelle(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            District district = c.Districts.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "İlçeler";
            return View(district);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IlceGuncelle(District p)
        {
            if (ModelState.IsValid)
            {
                District district = c.Districts.Find(p.Id);
                if (district == null)
                {
                    return HttpNotFound();
                }
                district.Ad = p.Ad;
                district.Nufus = p.Nufus;
                district.YuzOlcumu = p.YuzOlcumu;
                c.SaveChanges();
                TempData["SuccessMessage"] = "İlçe kaydı başarıyla güncellendi!";
                return RedirectToAction("IlceGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        public ActionResult TuristikYerGetir()
        {
            List<TouristPlace> model = c.TouristPlaces.ToList();
            ViewBag.ActiveMenu = "Turistik Yerler";
            return View(model);
        }

        [HttpGet]
        public ActionResult YeniTuristikYer()
        {
            ViewBag.ActiveMenu = "Turistik Yerler";
            return View(new TouristPlace());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult YeniTuristikYer(TouristPlace p, HttpPostedFileBase dosya)
        {
            p.GorselUrl = GorseliHazirla(dosya, p.GorselUrl, "GorselUrl");
            if (ModelState.IsValid)
            {
                c.TouristPlaces.Add(p);
                c.SaveChanges();
                TempData["SuccessMessage"] = "Turistik yer kaydı başarıyla eklendi!";
                return RedirectToAction("TuristikYerGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuristikYerSil(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            TouristPlace touristPlace = c.TouristPlaces.Find(id);
            if (touristPlace == null)
            {
                return HttpNotFound();
            }
            c.TouristPlaces.Remove(touristPlace);
            c.SaveChanges();
            GorselDeposu.Sil(touristPlace.GorselUrl);
            TempData["SuccessMessage"] = "Turistik yer kaydı başarıyla silindi!";
            return RedirectToAction("TuristikYerGetir");
        }

        public ActionResult TuristikYerDetay(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            TouristPlace touristPlace = c.TouristPlaces.Find(id);
            if (touristPlace == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "Turistik Yerler";
            return View(touristPlace);
        }

        public ActionResult TuristikYerGuncelle(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID parametresi eksik.");
            }
            TouristPlace touristPlace = c.TouristPlaces.Find(id);
            if (touristPlace == null)
            {
                return HttpNotFound();
            }
            ViewBag.ActiveMenu = "Turistik Yerler";
            return View(touristPlace);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuristikYerGuncelle(TouristPlace p, HttpPostedFileBase dosya)
        {
            p.GorselUrl = GorseliHazirla(dosya, p.GorselUrl, "GorselUrl");
            if (ModelState.IsValid)
            {
                TouristPlace touristPlace = c.TouristPlaces.Find(p.Id);
                if (touristPlace == null)
                {
                    return HttpNotFound();
                }
                touristPlace.Ad = p.Ad;
                touristPlace.Aciklama = p.Aciklama;
                string eskiGorsel = touristPlace.GorselUrl;
                touristPlace.GorselUrl = p.GorselUrl;
                c.SaveChanges();
                EskiGorseliSil(eskiGorsel, p.GorselUrl);
                TempData["SuccessMessage"] = "Turistik yer kaydı başarıyla güncellendi!";
                return RedirectToAction("TuristikYerGetir");
            }
            ViewBag.ErrorMessage = "Lütfen tüm alanları doğru bir şekilde doldurun.";
            return View(p);
        }

        // Dosya seçildiyse yükler ve yeni adresi döndürür, seçilmediyse yazılan bağlantıyı korur.
        private string GorseliHazirla(HttpPostedFileBase dosya, string adres, string alan)
        {
            if (!ModelState.IsValidField("Ad") || !ModelState.IsValidField("Aciklama") || !GorselDeposu.DosyaVar(dosya))
            {
                return adres;
            }

            ModelState.Remove(alan);
            string yeniAdres = GorselDeposu.Kaydet(dosya, out string hata);
            if (hata != null)
            {
                ModelState.AddModelError(alan, hata);
                return adres;
            }
            return yeniAdres;
        }

        private static void EskiGorseliSil(string eski, string yeni)
        {
            if (eski != yeni)
            {
                GorselDeposu.Sil(eski);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                c.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
