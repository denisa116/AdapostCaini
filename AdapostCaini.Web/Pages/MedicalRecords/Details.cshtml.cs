using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.MedicalRecords
{
    public class DetailsModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public DetailsModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public MedicalRecord MedicalRecord { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var record = await _context.MedicalRecord
                .Include(m => m.Dog)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (record == null) return NotFound();

            MedicalRecord = record;
            return Page();
        }
    }
}
