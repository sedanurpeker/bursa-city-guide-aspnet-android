using System.Linq;
using System.Web.Mvc;
using Sehir_Tanitim.Models;
using Sehir_Tanitim.Models.Siniflar;
using Sehir_Tanitim.Models.ViewModels;
using Sehir_Tanitim.Security;

namespace Sehir_Tanitim.Controllers
{
    public class AccountController : Controller
    {
        private readonly BursaContext c = new BursaContext();

        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (c.Users.Any(x => x.Email == model.Email))
            {
                ViewBag.ErrorMessage = "Bu email adresi zaten kullanılıyor.";
                return View(model);
            }

            c.Users.Add(new User
            {
                Ad = model.Ad,
                Soyad = model.Soyad,
                Email = model.Email,
                Sifre = Sifreleme.Hashle(model.Sifre),
                Rol = Roller.Uye
            });
            c.SaveChanges();
            TempData["SuccessMessage"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = c.Users.FirstOrDefault(x => x.Email == model.Email);
            bool eskiKayit = false;
            if (user == null || !Sifreleme.Dogrula(user.Sifre, model.Sifre, out eskiKayit))
            {
                ViewBag.ErrorMessage = "Email veya şifre yanlış.";
                return View(model);
            }
            if (eskiKayit)
            {
                // Düz metin saklanan eski şifre ilk girişte hash'e çevrilir.
                user.Sifre = Sifreleme.Hashle(model.Sifre);
                c.SaveChanges();
            }

            Session["UserId"] = user.Id;
            Session["UserName"] = user.Ad + " " + user.Soyad;
            Session["UserRole"] = user.Rol;
            TempData["SuccessMessage"] = "Giriş başarılı!";
            return user.Rol == Roller.Yonetici
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            TempData["SuccessMessage"] = "Çıkış yapıldı!";
            return RedirectToAction("Login");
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
