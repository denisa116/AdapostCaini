using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Dogs
{
    public class DetailsModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public DetailsModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public Dog Dog { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var dog = await _context.Dog
                .Include(d => d.Breed)
                .Include(d => d.Cage)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (dog == null) return NotFound();

            Dog = dog;
            return Page();
        }
    }
}
