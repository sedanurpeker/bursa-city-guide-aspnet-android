using System.Linq;
using System.Web.Mvc;
using Sehir_Tanitim.Models.Siniflar;
using Sehir_Tanitim.Models.ViewModels;

namespace Sehir_Tanitim.Controllers
{
    public class HomeController : Controller
    {
        private readonly BursaContext db = new BursaContext();

        public ActionResult Index()
        {
            var model = new AnaSayfaViewModel
            {
                Sliderlar = db.Sliders.OrderBy(x => x.Id).Take(5).ToList(),
                Yerler = db.TouristPlaces.OrderBy(x => x.Id).Take(3).ToList(),
                SonNufus = db.Populations.OrderByDescending(x => x.Yil).FirstOrDefault(),
                IlceSayisi = db.Districts.Count(),
                YerSayisi = db.TouristPlaces.Count()
            };
            return View(model);
        }

        public ActionResult Fotograflar()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
