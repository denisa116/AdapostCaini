using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BreedsController : ControllerBase
{
    private readonly AdapostCainiContext _context;

    public BreedsController(AdapostCainiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Breed>>> GetBreeds()
    {
        return await _context.Set<Breed>().AsNoTracking().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Breed>> GetBreed(int id)
    {
        var breed = await _context.Set<Breed>().FindAsync(id);
        if (breed == null) return NotFound();
        return breed;
    }

    [HttpPost]
    public async Task<ActionResult<Breed>> PostBreed([FromBody] Breed breed)
    {
        _context.Set<Breed>().Add(breed);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBreed), new { id = GetBreedId(breed) }, breed);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutBreed(int id, [FromBody] Breed breed)
    {
        if (id != GetBreedId(breed))
            return BadRequest("ID din URL nu corespunde cu ID din body.");

        _context.Entry(breed).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Set<Breed>().AnyAsync(b => GetBreedId(b) == id);
            if (!exists) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBreed(int id)
    {
        var used = await _context.Set<Dog>().AnyAsync(d => d.BreedID == id);
        if (used)
            return Conflict("Nu poți șterge rasa: există câini care o folosesc.");

        var breed = await _context.Set<Breed>().FindAsync(id);
        if (breed == null) return NotFound();

        _context.Set<Breed>().Remove(breed);
        await _context.SaveChangesAsync();

        return NoContent();
    }
   private static int GetBreedId(Breed breed)
    {
        var prop = typeof(Breed).GetProperty("ID") ?? typeof(Breed).GetProperty("Id");
        if (prop == null) return 0;
        return prop.GetValue(breed) is int v ? v : 0;
    }
}
