using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CagesController : ControllerBase
{
    private readonly AdapostCainiContext _context;

    public CagesController(AdapostCainiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cage>>> GetCages()
    {
        return await _context.Set<Cage>().AsNoTracking().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Cage>> GetCage(int id)
    {
        var cage = await _context.Set<Cage>().FindAsync(id);
        if (cage == null) return NotFound();
        return cage;
    }

    [HttpPost]
    public async Task<ActionResult<Cage>> PostCage([FromBody] Cage cage)
    {
        _context.Set<Cage>().Add(cage);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCage), new { id = GetCageId(cage) }, cage);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutCage(int id, [FromBody] Cage cage)
    {
        if (id != GetCageId(cage))
            return BadRequest("ID din URL nu corespunde cu ID din body.");

        _context.Entry(cage).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Set<Cage>().AnyAsync(c => GetCageId(c) == id);
            if (!exists) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCage(int id)
    {
        var used = await _context.Set<Dog>().AnyAsync(d => d.CageID == id);
        if (used)
            return Conflict("Nu poți șterge cușca: există câini care o folosesc.");

        var cage = await _context.Set<Cage>().FindAsync(id);
        if (cage == null) return NotFound();

        _context.Set<Cage>().Remove(cage);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static int GetCageId(Cage cage)
    {
        var prop = typeof(Cage).GetProperty("ID") ?? typeof(Cage).GetProperty("Id");
        if (prop == null) return 0;
        return prop.GetValue(cage) is int v ? v : 0;
    }
}
