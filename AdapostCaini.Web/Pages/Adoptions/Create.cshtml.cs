using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Adoptions
{
    public class CreateModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public CreateModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["AdopterID"] = new SelectList(_context.Adopter, "ID", "FullName");

            var availableDogs = await _context.Dog
                .Where(d => d.Status == DogStatus.Available)
                .OrderBy(d => d.Name)
                .ToListAsync();

            ViewData["DogID"] = new SelectList(availableDogs, "ID", "Name");

            return Page();
        }

        [BindProperty]
        public Adoption Adoption { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["AdopterID"] = new SelectList(_context.Adopter, "ID", "FullName", Adoption.AdopterID);

                var availableDogs = await _context.Dog
                    .Where(d => d.Status == DogStatus.Available)
                    .OrderBy(d => d.Name)
                    .ToListAsync();

                ViewData["DogID"] = new SelectList(availableDogs, "ID", "Name", Adoption.DogID);

                return Page();
            }

            _context.Adoption.Add(Adoption);

            if (Adoption.DogID.HasValue)
            {
                var dog = await _context.Dog.FirstOrDefaultAsync(d => d.ID == Adoption.DogID.Value);
                if (dog != null)
                {
                    dog.Status = DogStatus.Adopted;
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
