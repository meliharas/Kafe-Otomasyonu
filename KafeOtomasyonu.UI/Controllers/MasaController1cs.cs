using Microsoft.AspNetCore.Mvc;
using DataAccessLayer;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using EntityLayer;

namespace KafeOtomasyonu.UI.Controllers
{
   
    [Authorize(Roles = "Yönetici,Admin,Garson")]
    public class MasaController : Controller
    {
        private readonly KafeContext _context;

        public MasaController(KafeContext context)
        {
            _context = context;
        }

        
        public IActionResult Index()
        {
            var masalar = _context.Masalar.ToList();
            return View(masalar);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Masa m)
        {
            if (m != null)
            {
                m.Durum = false;
                _context.Masalar.Add(m);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(m);
        }
    }
}