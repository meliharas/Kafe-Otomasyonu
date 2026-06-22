using System.ComponentModel.DataAnnotations.Schema;

namespace EntityLayer
{
    public class Urun
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public decimal Fiyat { get; set; }
        public bool Durum { get; set; }
        public int KategoriId { get; set; }
        public virtual Kategori Kategori { get; set; }
    }
}