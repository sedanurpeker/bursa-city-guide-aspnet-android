using System.Data.Entity;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Sehir_Tanitim.Migrations;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // Veritabanını ilk erişimde oluşturur veya son sürüme getirir.
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<BursaContext, Configuration>());

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }
}
