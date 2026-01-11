using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AdoptionsController : ControllerBase
{
    private readonly AdapostCainiContext _context;

    public AdoptionsController(AdapostCainiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Adoption>>> GetAdoptions()
    {
        return await _context.Set<Adoption>()
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Adoption>> GetAdoption(int id)
    {
        var adoption = await _context.Set<Adoption>().FindAsync(id);
        if (adoption == null) return NotFound();
        return adoption;
    }

    [HttpPost]
    public async Task<ActionResult<Adoption>> PostAdoption([FromBody] Adoption adoption)
    {
        if (adoption.DogID.HasValue)
        {
            var dogOk = await _context.Set<Dog>().AnyAsync(d => d.ID == adoption.DogID.Value);
            if (!dogOk) return BadRequest("DogID invalid.");
        }

        if (adoption.AdopterID.HasValue)
        {
            var adopterOk = await _context.Set<Adopter>().AnyAsync(a => a.ID == adoption.AdopterID.Value);
            if (!adopterOk) return BadRequest("AdopterID invalid.");
        }

        _context.Set<Adoption>().Add(adoption);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAdoption), new { id = adoption.ID }, adoption);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutAdoption(int id, [FromBody] Adoption adoption)
    {
        if (id != adoption.ID) return BadRequest("ID mismatch.");

        if (adoption.DogID.HasValue)
        {
            var dogOk = await _context.Set<Dog>().AnyAsync(d => d.ID == adoption.DogID.Value);
            if (!dogOk) return BadRequest("DogID invalid.");
        }

        if (adoption.AdopterID.HasValue)
        {
            var adopterOk = await _context.Set<Adopter>().AnyAsync(a => a.ID == adoption.AdopterID.Value);
            if (!adopterOk) return BadRequest("AdopterID invalid.");
        }

        _context.Entry(adoption).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Set<Adoption>().AnyAsync(x => x.ID == id);
            if (!exists) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAdoption(int id)
    {
        var adoption = await _context.Set<Adoption>().FindAsync(id);
        if (adoption == null) return NotFound();

        _context.Set<Adoption>().Remove(adoption);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
