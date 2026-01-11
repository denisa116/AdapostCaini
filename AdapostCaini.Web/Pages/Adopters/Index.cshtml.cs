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
    public class IndexModel : PageModel
    {
        private readonly AdapostCaini.Web.Data.AdapostCainiContext _context;

        public IndexModel(AdapostCaini.Web.Data.AdapostCainiContext context)
        {
            _context = context;
        }

        public IList<Adopter> Adopter { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Adopter = await _context.Adopter.ToListAsync();
        }
    }
}
