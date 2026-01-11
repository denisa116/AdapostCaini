using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;


namespace AdapostCaini.Web.Pages.Breeds
{
    [Authorize(Roles = "Admin")]

    public class CreateModel : PageModel
    {
        private readonly AdapostCaini.Web.Data.AdapostCainiContext _context;

        public CreateModel(AdapostCaini.Web.Data.AdapostCainiContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Breed Breed { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Breed.Add(Breed);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
