using System.Collections.Generic;

namespace EntityLayer
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; }
        public virtual List<Urun> Urunler { get; set; }
    }
}