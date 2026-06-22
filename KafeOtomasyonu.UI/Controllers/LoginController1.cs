using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using DataAccessLayer;
using EntityLayer;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace KafeOtomasyonu.UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly KafeContext _context;

        public LoginController(KafeContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(Kullanici p)
        {
            
            var bilgiler = _context.Kullanicilar
                .FirstOrDefault(x => x.KullaniciAd == p.KullaniciAd && x.Sifre == p.Sifre);

            if (bilgiler != null)
            {
             
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, bilgiler.KullaniciAd),
                    new Claim(ClaimTypes.Role, bilgiler.Rol.Trim()) 
                };

                var useridentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
                ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                if (bilgiler.Rol == "Yönetici" || bilgiler.Rol == "Admin")
                {
                    return RedirectToAction("Index", "Kategori");
                }
                else if (bilgiler.Rol == "Mutfak")
                {
                    return RedirectToAction("Index", "Mutfak");
                }
                else if (bilgiler.Rol == "Garson")
                {
                    return RedirectToAction("Index", "Siparis");
                }
                else
                {
                    return RedirectToAction("Index", "Login");
                }
            }

                TempData["Hata"] = "Kullanıcı adı veya şifre veritabanında bulunamadı!";
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Login");
        }
        [HttpGet]
        public IActionResult KimimBen()
        {
            if (User.Identity.IsAuthenticated)
            {
                var rol = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;
                return Content($"Giriş Başarılı Kanka!\nSenin Adın: {User.Identity.Name}\nSenin Rolün: '{rol}'");
            }
            return Content("GİRİŞ YAPILMAMIŞ! (Sistem seni hiç tanımıyor, çerez oluşmamış!)");
        }
    }
}