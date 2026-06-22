using System.Data.Entity;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;

public class RaporController : Controller
{
    private readonly KafeContext _context;

    public RaporController(KafeContext context)
    {
        _context = context;
    }

    public IActionResult Index(DateTime? baslangic, DateTime? bitis)
    {
        
        var start = baslangic ?? DateTime.Today;
        var end = bitis ?? DateTime.Today.AddDays(1).AddTicks(-1);

        
        var siparisler = _context.Siparisler
            .Where(x => x.SiparisTarihi >= start && x.SiparisTarihi <= end)
            .ToList();

        
        ViewBag.Baslangic = start.ToString("yyyy-MM-dd");
        ViewBag.Bitis = end.ToString("yyyy-MM-dd");

        
        ViewBag.ToplamCiro = siparisler.Sum(x => (decimal?)x.ToplamTutar) ?? 0;

        ViewBag.NakitToplam = siparisler
            .Where(x => x.OdemeTipi == "Nakit")
            .Sum(x => (decimal?)x.ToplamTutar) ?? 0;

        ViewBag.KartToplam = siparisler
            .Where(x => x.OdemeTipi == "Kredi Kartı")
            .Sum(x => (decimal?)x.ToplamTutar) ?? 0;

        
        var detaylar = _context.SiparisDetaylari
            .Include(x => x.Urun)
            .Include(x => x.Siparis)
            .Where(x => x.Siparis.SiparisTarihi >= start && x.Siparis.SiparisTarihi <= end)
            .ToList();

        var popülerUrun = detaylar
            .GroupBy(x => x.Urun != null ? x.Urun.UrunAdi : "Bilinmeyen")
            .OrderByDescending(g => g.Count())
            .Select(g => new { Ad = g.Key, Adet = g.Count() })
            .FirstOrDefault();

        ViewBag.EnCokSatan = popülerUrun?.Ad ?? "Satış Yok";
        ViewBag.EnCokSatanAdet = popülerUrun?.Adet ?? 0;

        
        int adet = siparisler.Count();
        ViewBag.SiparisSayisi = adet;
        ViewBag.OrtalamaAdisyon = adet > 0 ? (ViewBag.ToplamCiro / adet) : 0;

        return View(siparisler);
    }
}