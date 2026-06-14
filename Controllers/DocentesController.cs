using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocentesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DocentesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Docente>>> GetDocentes()
    {
        return await _context.Docentes
            .Where(d => d.Estado)
            .OrderBy(d => d.Apellidos)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Docente>> GetDocente(int id)
    {
        var docente = await _context.Docentes.FindAsync(id);
        if (docente == null) return NotFound();
        return docente;
    }

    [HttpGet("{idDocente}/materias/{anioLectivo}")]
    public async Task<ActionResult> GetMateriasByDocente(int idDocente, int anioLectivo)
    {
        var materias = await _context.DocenteMaterias
            .Include(dm => dm.Materia)
            .Include(dm => dm.Clase)
            .Where(dm => dm.IdDocente == idDocente && dm.AnioLectivo == anioLectivo && dm.Estado)
            .Select(dm => new
            {
                dm.IdDocenteMateria,
                dm.IdMateria,
                dm.Materia!.NombreMateria,
                dm.Materia.TipoMateria,
                dm.IdClase,
                dm.Clase!.NombreClase,
                dm.Clase.Seccion
            })
            .ToListAsync();

        return Ok(materias);
    }

    [HttpGet("{idDocente}/clases/{anioLectivo}")]
    public async Task<ActionResult> GetClasesByDocente(int idDocente, int anioLectivo)
    {
        var clases = await _context.DocenteMaterias
            .Include(dm => dm.Clase)
            .Where(dm => dm.IdDocente == idDocente && dm.AnioLectivo == anioLectivo && dm.Estado)
            .Select(dm => new
            {
                dm.IdClase,
                dm.Clase!.NombreClase,
                dm.Clase.Seccion
            })
            .Distinct()
            .ToListAsync();

        return Ok(clases);
    }

    [HttpPost]
    public async Task<ActionResult<Docente>> PostDocente(Docente docente)
    {
        _context.Docentes.Add(docente);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDocente), new { id = docente.IdDocente }, docente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutDocente(int id, Docente docente)
    {
        if (id != docente.IdDocente) return BadRequest();
        _context.Entry(docente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocente(int id)
    {
        var docente = await _context.Docentes.FindAsync(id);
        if (docente == null) return NotFound();
        docente.Estado = false;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Docente desactivado" });
    }
}