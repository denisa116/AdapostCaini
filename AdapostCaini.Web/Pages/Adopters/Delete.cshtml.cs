using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Adopters
{
    public class DeleteModel : PageModel
    {
        private readonly AdapostCaini.Web.Data.AdapostCainiContext _context;

        public DeleteModel(AdapostCaini.Web.Data.AdapostCainiContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Adopter Adopter { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adopter = await _context.Adopter.FirstOrDefaultAsync(m => m.ID == id);

            if (adopter is not null)
            {
                Adopter = adopter;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adopter = await _context.Adopter.FindAsync(id);
            if (adopter != null)
            {
                Adopter = adopter;
                _context.Adopter.Remove(Adopter);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
