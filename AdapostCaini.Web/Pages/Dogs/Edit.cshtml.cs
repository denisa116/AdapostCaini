using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdapostCaini.Web.Pages.Dogs
{
    [Authorize(Roles = "Admin")]

    public class EditModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public EditModel(AdapostCainiContext context)
        {
            _context = context;
        }

        [BindProperty]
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

            ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "Name", Dog.BreedID);
            ViewData["CageID"] = new SelectList(_context.Cage, "ID", "Code", Dog.CageID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // IMPORTANT: repopulăm dropdown-urile când rămânem pe pagină
                ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "Name", Dog.BreedID);
                ViewData["CageID"] = new SelectList(_context.Cage, "ID", "Code", Dog.CageID);
                return Page();
            }

            _context.Attach(Dog).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DogExists(Dog.ID)) return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private bool DogExists(int id)
        {
            return _context.Dog.Any(e => e.ID == id);
        }
    }
}
