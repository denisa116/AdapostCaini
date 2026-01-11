using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Pages.Dogs
{
    public class IndexModel : PageModel
    {
        private readonly AdapostCainiContext _context;

        public IndexModel(AdapostCainiContext context)
        {
            _context = context;
        }

        public IList<Dog> Dog { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public bool OnlyAvailable { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? BreedID { get; set; }

        public SelectList? BreedList { get; set; }

        public async Task OnGetAsync()
        {
            BreedList = new SelectList(
                await _context.Breed.OrderBy(b => b.Name).ToListAsync(),
                "ID",
                "Name"
            );

            var dogsQuery = _context.Dog
                .Include(d => d.Breed)
                .Include(d => d.Cage)
                .AsQueryable();

            if (OnlyAvailable)
            {
                dogsQuery = dogsQuery.Where(d => d.Status == DogStatus.Available);
            }

            if (BreedID.HasValue)
            {
                dogsQuery = dogsQuery.Where(d => d.BreedID == BreedID.Value);
            }

            Dog = await dogsQuery
                .OrderBy(d => d.Name)
                .ToListAsync();
        }
    }
}
