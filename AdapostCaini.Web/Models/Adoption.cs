using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public class Adoption
    {
        public int ID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Adoption Date")]
        public DateTime AdoptionDate { get; set; }

        public int? DogID { get; set; }
        public Dog? Dog { get; set; }

        public int? AdopterID { get; set; }
        public Adopter? Adopter { get; set; }

        [StringLength(200)]
        public string? Notes { get; set; }
    }
}
