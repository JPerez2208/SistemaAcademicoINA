using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EstudiantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Estudiante>>> GetEstudiantes()
    {
        return await _context.Estudiantes
            .Where(e => e.Estado)
            .OrderBy(e => e.Apellidos)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Estudiante>> GetEstudiante(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null)
            return NotFound();
        return estudiante;
    }

    [HttpGet("codigo/{codigo}")]
    public async Task<ActionResult<Estudiante>> GetEstudianteByCodigo(string codigo)
    {
        var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.CodigoEstudiante == codigo);
        if (estudiante == null)
            return NotFound();
        return estudiante;
    }

    [HttpGet("clase/{idClase}")]
    public async Task<ActionResult<IEnumerable<Estudiante>>> GetEstudiantesByClase(int idClase)
    {
        var estudiantes = await _context.Inscripciones
            .Where(i => i.IdClase == idClase && i.AnioLectivo == DateTime.Now.Year)
            .Select(i => i.IdEstudiante)
            .ToListAsync();

        var resultado = await _context.Estudiantes
            .Where(e => estudiantes.Contains(e.IdEstudiante) && e.Estado)
            .OrderBy(e => e.Apellidos)
            .ToListAsync();

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<Estudiante>> PostEstudiante(Estudiante estudiante)
    {
        _context.Estudiantes.Add(estudiante);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEstudiante), new { id = estudiante.IdEstudiante }, estudiante);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutEstudiante(int id, Estudiante estudiante)
    {
        if (id != estudiante.IdEstudiante)
            return BadRequest();

        _context.Entry(estudiante).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEstudiante(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null)
            return NotFound();

        estudiante.Estado = false;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Estudiante desactivado" });
    }
}