using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public enum DogStatus
    {
        Available,
        Adopted,
        MedicalCare
    }
    public class Dog
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Range(0, 30)]
        public int Age { get; set; }

        [Required]
        [Display(Name = "Arrival Date")]
        [DataType(DataType.Date)]
        public DateTime ArrivalDate { get; set; }

        [Display(Name = "Status")]
        public DogStatus Status { get; set; } = DogStatus.Available;

        [Display(Name = "Breed")]
        public int? BreedID { get; set; }
        public Breed? Breed { get; set; }

        [Display(Name = "Cage")]
        public int? CageID { get; set; }
        public Cage? Cage { get; set; }

        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
        public ICollection<Adoption>? Adoptions { get; set; }

    }
}
