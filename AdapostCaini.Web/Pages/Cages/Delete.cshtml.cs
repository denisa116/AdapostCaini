using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;


namespace AdapostCaini.Web.Pages.Cages
{
    [Authorize(Roles = "Admin")]

    public class DeleteModel : PageModel
    {
        private readonly AdapostCaini.Web.Data.AdapostCainiContext _context;

        public DeleteModel(AdapostCaini.Web.Data.AdapostCainiContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Cage Cage { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cage = await _context.Cage.FirstOrDefaultAsync(m => m.ID == id);

            if (cage is not null)
            {
                Cage = cage;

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

            var cage = await _context.Cage.FindAsync(id);
            if (cage != null)
            {
                Cage = cage;
                _context.Cage.Remove(Cage);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
