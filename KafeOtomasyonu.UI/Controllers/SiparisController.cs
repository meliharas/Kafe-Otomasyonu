using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using DataAccessLayer;
using EntityLayer;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace KafeOtomasyonu.UI.Controllers
{
    public class SiparisController : Controller
    {
        private readonly KafeContext _context;
        private readonly IHubContext<SiparisHub> _hubContext;

        public SiparisController(KafeContext context, IHubContext<SiparisHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            var masalar = _context.Masalar.ToList();
            return View(masalar);
        }

        
        public IActionResult Detay(int id) 
        {
            var masa = _context.Masalar.Find(id);
            if (masa == null) return RedirectToAction("Index");

            ViewBag.MasaId = id;
            ViewBag.MasaNo = masa.MasaNo;

            var urunler = _context.Urunler.ToList();
            var aktifSiparis = _context.Siparisler.FirstOrDefault(x => x.MasaId == id && x.Durum == "Açık");

            if (aktifSiparis != null)
            {
                ViewBag.SiparisID = aktifSiparis.Id;

                
                var detaylar = _context.SiparisDetaylari
                                       .Include(x => x.Urun)
                                       .Where(x => x.SiparisId == aktifSiparis.Id)
                                       .ToList();

                return View(Tuple.Create(urunler, detaylar));
            }

            return View(Tuple.Create(urunler, new List<SiparisDetay>()));
        }

        
        [HttpPost]
        public async Task<IActionResult> SepeteEkle(int masaId, int urunId, int adet)
        {
            var urun = _context.Urunler.Find(urunId);
            if (urun == null) return Content("Hata: Ürün bulunamadı!");

            var aktifSiparis = _context.Siparisler.FirstOrDefault(x => x.MasaId == masaId && x.Durum == "Açık");

            if (aktifSiparis == null)
            {
                aktifSiparis = new Siparis
                {
                    MasaId = masaId,
                    SiparisTarihi = DateTime.Now,
                    Durum = "Açık",
             
                };
                _context.Siparisler.Add(aktifSiparis);

                var masa = _context.Masalar.Find(masaId);
                if (masa != null) masa.Durum = true;

                _context.SaveChanges();
            }

            var varolanDetay = _context.SiparisDetaylari
                .FirstOrDefault(x => x.SiparisId == aktifSiparis.Id && x.UrunId == urunId);

            if (varolanDetay != null)
            {
                varolanDetay.Adet += adet;
            }
            else
            {
                var yeniDetay = new SiparisDetay
                {
                    SiparisId = aktifSiparis.Id,
                    UrunId = urunId,
                    Adet = adet,
                    BirimFiyat = urun.Fiyat,
                    Durum = "Bekliyor"
                };
                _context.SiparisDetaylari.Add(yeniDetay);
            }

            _context.SaveChanges();

            if (_hubContext != null)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveNewOrder");
            }

            return RedirectToAction("Detay", new { id = masaId });
        }

     
        public IActionResult Sil(int id, int masaId)
        {
            var detay = _context.SiparisDetaylari.Find(id);
            if (detay != null)
            {
                int siparisId = detay.SiparisId ;

                _context.SiparisDetaylari.Remove(detay);
                _context.SaveChanges();

                var kalanUrun = _context.SiparisDetaylari.Any(x => x.SiparisId == siparisId);
                if (!kalanUrun)
                {
                    var siparis = _context.Siparisler.Find(siparisId);
                    if (siparis != null) _context.Siparisler.Remove(siparis);

                    var masa = _context.Masalar.Find(masaId);
                    if (masa != null) masa.Durum = false;

                    _context.SaveChanges();
                }
            }
            return RedirectToAction("Detay", new { id = masaId });
        }

        
        public IActionResult OdemeAl(int id, string tip)
        {
            var siparis = _context.Siparisler.Find(id);
            var detaylar = _context.SiparisDetaylari.Where(x => x.SiparisId == id).ToList();

            if (siparis != null)
            {
                
                decimal toplam = detaylar.Sum(x => (x.Adet  ) * (x.BirimFiyat  ));

                siparis.Durum = "Kapalı";
                siparis.ToplamTutar = toplam;
                siparis.OdemeTipi = tip;
                siparis.SiparisTarihi = DateTime.Now; 

                var masa = _context.Masalar.Find(siparis.MasaId);
                if (masa != null) masa.Durum = false;

                _context.SaveChanges();
            }
            return RedirectToAction("Index"); 
        }

        public IActionResult Fis(int id) 
        {
            var siparis = _context.Siparisler
                .Include(x => x.Masa)
                .Include(x => x.SiparisDetaylari)
                .ThenInclude(d => d.Urun)
                .FirstOrDefault(x => x.Id == id);

            if (siparis == null) return RedirectToAction("Index");

            return View(siparis);
        }

    }
}