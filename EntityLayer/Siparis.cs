namespace EntityLayer
{
    public class Siparis
    {
        public int Id { get; set; }
        public int MasaId { get; set; }
        public DateTime SiparisTarihi { get; set; }
        public string Durum { get; set; } 

        public decimal ToplamTutar { get; set; } 
        public string OdemeTipi { get; set; }   

        public virtual Masa Masa { get; set; }
        public virtual List<SiparisDetay> SiparisDetaylari { get; set; }
    }
}