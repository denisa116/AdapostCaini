using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using AdapostCaini.Web.Data;
using AdapostCaini.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdapostCaini.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DogsController : ControllerBase
{
    private readonly AdapostCainiContext _context;

    public DogsController(AdapostCainiContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Dog>>> GetDogs()
    {
        return await _context.Set<Dog>().AsNoTracking().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Dog>> GetDog(int id)
    {
        var dog = await _context.Set<Dog>().FindAsync(id);

        if (dog == null)
            return NotFound();

        return dog;
    }

    [HttpPost]
    public async Task<ActionResult<Dog>> PostDog([FromBody] Dog dog)
    {

        _context.Set<Dog>().Add(dog);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDog), new { id = GetDogId(dog) }, dog);
    }




    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutDog(int id, [FromBody] Dog dog)
    {
        if (id != dog.ID)
            return BadRequest("ID din URL nu corespunde cu ID din body.");

        _context.Entry(dog).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Set<Dog>().AnyAsync(d => d.ID == id);
            if (!exists)
                return NotFound();

            throw;
        }

        return NoContent();
    }



    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDog(int id)
    {
        var dog = await _context.Set<Dog>().FindAsync(id);
        if (dog == null)
            return NotFound();

        _context.Set<Dog>().Remove(dog);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static int GetDogId(Dog dog)
    {
        var prop = typeof(Dog).GetProperty("Id") ?? typeof(Dog).GetProperty("DogId");
        if (prop == null) return 0;

        var value = prop.GetValue(dog);
        return value is int i ? i : 0;
    }
}
