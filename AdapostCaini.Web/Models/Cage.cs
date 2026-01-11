using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public class Cage
    {
        public int ID { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Cage Code")]
        public string Code { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        public ICollection<Dog>? Dogs { get; set; }
    }
}
