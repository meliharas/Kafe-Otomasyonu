using DataAccessLayer;
using EntityLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Linq;

namespace KafeOtomasyonu.UI.Controllers
{
    [Authorize(Roles = "Yönetici")]
    public class UrunController : Controller
    {
        private readonly KafeContext _context;
        public UrunController(KafeContext context) { _context = context; }

        public IActionResult Index()
        {
            var urunler = _context.Urunler.Include(x => x.Kategori).ToList();
            return View(urunler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            ViewBag.KategoriListesi = (from x in _context.Kategoriler.ToList()
                                       select new SelectListItem
                                       {
                                           Text = x.KategoriAdi,
                                           Value = x.Id.ToString()
                                       }).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Urun p)
        {
            if (p != null && !string.IsNullOrEmpty(p.UrunAdi))
            {
                _context.Urunler.Add(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Kategoriler = (from x in _context.Kategoriler.ToList()
                                   select new SelectListItem
                                   {
                                       Text = x.KategoriAdi,
                                       Value = x.Id.ToString()
                                   }).ToList();

            return View(p);
        }

        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var urun = _context.Urunler.Find(id);
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi");
            return View(urun);
        }

        [HttpPost]
        public IActionResult Guncelle(Urun p)
        {
            _context.Urunler.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Sil(int id)
        {
            bool siparisteVarMi = _context.SiparisDetaylari.Any(x => x.UrunId == id);

            if (siparisteVarMi)
            {
                TempData["Hata"] = "Bu ürün geçmiş adisyonlarda kullanıldığı için silinemez! Sadece fiyatını güncelleyebilirsiniz.";
                return RedirectToAction("Index");
            }

            var urun = _context.Urunler.Find(id);
            if (urun != null)
            {
                _context.Urunler.Remove(urun);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}