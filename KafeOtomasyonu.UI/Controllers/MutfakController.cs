using Microsoft.AspNetCore.Mvc;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KafeOtomasyonu.UI.Controllers
{
    public class MutfakController : Controller
    {
        private readonly KafeContext _context;
        public MutfakController(KafeContext context) { _context = context; }

        public IActionResult Index()
        {
            
            var siparisler = _context.SiparisDetaylari
                .Include(x => x.Urun)
                .Include(x => x.Siparis).ThenInclude(s => s.Masa)
                .Where(x => x.Durum == "Bekliyor" || x.Durum == "Hazırlanıyor")
                .OrderBy(x => x.Siparis.SiparisTarihi)
                .ToList();

            return View(siparisler);
        }

        [HttpPost]
        public IActionResult DurumGuncelle(int id, string yeniDurum)
        {
            var detay = _context.SiparisDetaylari.Find(id);
            if (detay != null)
            {
                detay.Durum = yeniDurum; 
                _context.SaveChanges();
            }
            return Ok(); 
        }
    }
}