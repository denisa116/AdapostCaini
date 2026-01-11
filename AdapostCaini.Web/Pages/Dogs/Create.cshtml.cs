using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;


namespace AdapostCaini.Web.Pages.Dogs
{
    [Authorize(Roles = "Admin")]

    public class CreateModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public CreateModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "Name");
            ViewData["CageID"] = new SelectList(_context.Cage, "ID", "Code");
            return Page();
        }

        [BindProperty]
        public Dog Dog { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["BreedID"] = new SelectList(_context.Breed, "ID", "Name");
                ViewData["CageID"] = new SelectList(_context.Cage, "ID", "Code");
                return Page();
            }

            _context.Dog.Add(Dog);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
