using DataAccessLayer;
using EntityLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace KafeOtomasyonu.UI.Controllers
{
    [Authorize] 
    public class KategoriController : Controller
    {
        private readonly KafeContext _context;
        public KategoriController(KafeContext context) { _context = context; }

        public IActionResult Index()
        {
            var kategoriler = _context.Kategoriler.ToList();
            return View(kategoriler);
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Ekle(EntityLayer.Kategori p)
        {
            p.Id = 0;

            _context.Kategoriler.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            var kategori = _context.Kategoriler.Find(id);

            var urunVarMi = _context.Urunler.Any(x => x.KategoriId == id);
            if (urunVarMi)
            {
                return RedirectToAction("Index");
            }

            _context.Kategoriler.Remove(kategori);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}