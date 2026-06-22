using System.ComponentModel.DataAnnotations.Schema;

namespace EntityLayer
{
    public class Masa
    {
        public int Id { get; set; }
        public bool Durum { get; set; }

        public string MasaNo { get; set; }



    }
}