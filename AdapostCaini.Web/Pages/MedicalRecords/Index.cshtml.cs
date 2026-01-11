using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.MedicalRecords
{
    public class IndexModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public IndexModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public IList<MedicalRecord> MedicalRecord { get; set; } = default!;

        public async Task OnGetAsync()
        {
            MedicalRecord = await _context.MedicalRecord
                .Include(m => m.Dog)
                .ToListAsync();
        }
    }
}
