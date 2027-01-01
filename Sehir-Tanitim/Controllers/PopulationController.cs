using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Sehir_Tanitim.Filters;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim.Controllers
{
    [AuthorizeMember]
    public class PopulationController : Controller
    {
        private readonly BursaContext db = new BursaContext();

        public ActionResult Index()
        {
            List<Population> model = db.Populations.OrderByDescending(x => x.Yil).ToList();
            return View(model);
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
