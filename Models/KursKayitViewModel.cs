using System.ComponentModel.DataAnnotations;

namespace efCoreApp1.Models
{
    public class KursKayitViewModel
    {
        [Key]
        public int KayitId { get; set; }
        public int OgrenciId { get; set; }
        public int KursId { get; set; }
    }
}
