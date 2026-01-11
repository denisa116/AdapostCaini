using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Adopters
{
    public class DetailsModel : PageModel
    {
        private readonly AdapostCaini.Web.Data.AdapostCainiContext _context;

        public DetailsModel(AdapostCaini.Web.Data.AdapostCainiContext context)
        {
            _context = context;
        }

        public Adopter Adopter { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adopter = await _context.Adopter.FirstOrDefaultAsync(m => m.ID == id);

            if (adopter is not null)
            {
                Adopter = adopter;

                return Page();
            }

            return NotFound();
        }
    }
}
