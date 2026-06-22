using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityLayer
{
    [Table("Kullanici")]
    public class Kullanici

    {
        [Key]
        public int Id { get; set; }

        public string KullaniciAd { get; set; }

        public string Sifre { get; set; }

        public string Rol { get; set; }

      
    }
}