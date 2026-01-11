using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Adoptions
{
    public class IndexModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public IndexModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public IList<Adoption> Adoption { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Adoption = await _context.Adoption
                .Include(a => a.Adopter)
                .Include(a => a.Dog)
                .ToListAsync();
        }
    }
}
