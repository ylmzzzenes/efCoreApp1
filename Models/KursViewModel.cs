using efCoreApp1.Data;
using System.ComponentModel.DataAnnotations;

namespace efCoreApp1.Models
{
    public class KursViewModel
    {
        public int? KursId { get;set; }
        [Required]
        public string? Baslik { get; set; }
        public int? OgretmenId { get;set; }
        public ICollection<KursKayit> KursKayitlari { get; set; } = new List<KursKayit>();
    }
}
