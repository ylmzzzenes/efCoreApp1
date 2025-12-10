using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace efCoreApp1.Data
{
    public class Ogretmen
    {
        [Key]
        [Display(Name ="Öğretmen Id")]
        public int OgretmenId { get;set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string AdSoyad
        {
            get
            {
                return this.Ad + " " + this.Soyad;
            }
        }
        public string? Eposta { get; set; }
        public string? Telefon { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString ="{0:dd-mm-yyyy}", ApplyFormatInEditMode=false)]
        public DateTime BaslamaTarihi { get; set; }
        public ICollection<Kurs> Kurslar { get; set; } = new List<Kurs>();
    }
}
