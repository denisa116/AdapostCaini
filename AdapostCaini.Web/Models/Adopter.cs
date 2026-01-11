using System.ComponentModel.DataAnnotations;

namespace AdapostCaini.Web.Models
{
    public class Adopter
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [Display(Name = "Full Name")]
        public string FullName => FirstName + " " + LastName;

        public ICollection<Adoption>? Adoptions { get; set; }
    }
}
