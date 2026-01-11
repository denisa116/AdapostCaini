using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public class Breed
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Breed Name")]
        public string Name { get; set; }

        public ICollection<Dog>? Dogs { get; set; }
    }
}
