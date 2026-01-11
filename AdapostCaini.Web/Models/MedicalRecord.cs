using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public class MedicalRecord
    {
        public int ID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Visit Date")]
        public DateTime VisitDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Procedure { get; set; }

        [StringLength(200)]
        public string? VetName { get; set; }

        public int? DogID { get; set; }
        public Dog? Dog { get; set; }
    }
}
