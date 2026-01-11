using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace AdapostCaini.Web.Pages.MedicalRecords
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
            ViewData["DogID"] = new SelectList(_context.Dog, "ID", "Name");
            return Page();
        }

        [BindProperty]
        public MedicalRecord MedicalRecord { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["DogID"] = new SelectList(_context.Dog, "ID", "Name", MedicalRecord.DogID);
                return Page();
            }

            _context.MedicalRecord.Add(MedicalRecord);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
