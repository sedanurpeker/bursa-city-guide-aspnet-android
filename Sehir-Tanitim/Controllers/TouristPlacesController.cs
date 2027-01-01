using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Sehir_Tanitim.Filters;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim.Controllers
{
    [AuthorizeMember]
    public class TouristPlacesController : Controller
    {
        private readonly BursaContext db = new BursaContext();

        public ActionResult Index()
        {
            List<TouristPlace> model = db.TouristPlaces.OrderBy(x => x.Id).ToList();
            return View(model);
        }

        public ActionResult Detay(int? id)
        {
            TouristPlace yer = id.HasValue ? db.TouristPlaces.Find(id) : null;
            if (yer == null)
            {
                return HttpNotFound();
            }
            return View(yer);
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
