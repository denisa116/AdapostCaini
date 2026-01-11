using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdapostCaini.Web.Pages.MedicalRecords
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
        public MedicalRecord MedicalRecord { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalrecord = await _context.MedicalRecord.FirstOrDefaultAsync(m => m.ID == id);

            if (medicalrecord is not null)
            {
                MedicalRecord = medicalrecord;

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

            var medicalrecord = await _context.MedicalRecord.FindAsync(id);
            if (medicalrecord != null)
            {
                MedicalRecord = medicalrecord;
                _context.MedicalRecord.Remove(MedicalRecord);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
