using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Adoptions
{
    public class DetailsModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public DetailsModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public Adoption Adoption { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var adoption = await _context.Adoption
                .Include(a => a.Dog)
                .Include(a => a.Adopter)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (adoption == null) return NotFound();

            Adoption = adoption;
            return Page();
        }
    }
}
