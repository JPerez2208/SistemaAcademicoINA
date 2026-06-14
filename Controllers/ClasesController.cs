using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClasesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClasesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Clase>>> GetClases()
    {
        return await _context.Clases
            .Where(c => c.Estado)
            .OrderBy(c => c.NombreClase)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Clase>> GetClase(int id)
    {
        var clase = await _context.Clases.FindAsync(id);
        if (clase == null)
            return NotFound();
        return clase;
    }

    [HttpGet("nivel/{idNivel}")]
    public async Task<ActionResult<IEnumerable<Clase>>> GetClasesByNivel(int idNivel)
    {
        var clases = await _context.Clases
            .Where(c => c.IdNivel == idNivel && c.Estado)
            .ToListAsync();
        return Ok(clases);
    }

    [HttpPost]
    public async Task<ActionResult<Clase>> PostClase(Clase clase)
    {
        _context.Clases.Add(clase);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetClase), new { id = clase.IdClase }, clase);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutClase(int id, Clase clase)
    {
        if (id != clase.IdClase)
            return BadRequest();

        _context.Entry(clase).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClase(int id)
    {
        var clase = await _context.Clases.FindAsync(id);
        if (clase == null)
            return NotFound();

        clase.Estado = false;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Clase desactivada" });
    }
}