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


namespace AdapostCaini.Web.Pages.Breeds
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
        public Breed Breed { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var breed = await _context.Breed.FirstOrDefaultAsync(m => m.ID == id);

            if (breed is not null)
            {
                Breed = breed;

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

            var breed = await _context.Breed.FindAsync(id);
            if (breed != null)
            {
                Breed = breed;
                _context.Breed.Remove(Breed);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
