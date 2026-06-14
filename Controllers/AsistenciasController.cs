using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AsistenciasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("clase/{idClase}/{fecha}")]
    public async Task<ActionResult> GetAsistenciasClase(int idClase, DateTime fecha)
    {
        var asistencias = await _context.Asistencias
            .Where(a => a.IdClase == idClase && a.Fecha.Date == fecha.Date)
            .Select(a => new
            {
                a.IdAsistencia,
                a.IdEstudiante,
                a.Estado,
                a.HoraRegistro,
                a.MinutosTarde,
                a.Observaciones
            })
            .ToListAsync();

        return Ok(asistencias);
    }

    [HttpGet("estudiante/{idEstudiante}/{anioLectivo}")]
    public async Task<ActionResult> GetAsistenciasByEstudiante(int idEstudiante, int anioLectivo)
    {
        var asistencias = await _context.Asistencias
            .Where(a => a.IdEstudiante == idEstudiante && a.Fecha.Year == anioLectivo)
            .OrderByDescending(a => a.Fecha)
            .Select(a => new
            {
                a.IdAsistencia,
                a.Fecha,
                a.Estado,
                a.HoraRegistro,
                a.MinutosTarde,
                a.Justificacion
            })
            .ToListAsync();

        return Ok(asistencias);
    }

    [HttpPost]
    public async Task<ActionResult<Asistencia>> PostAsistencia(Asistencia asistencia)
    {
        var existe = await _context.Asistencias
            .AnyAsync(a => a.IdEstudiante == asistencia.IdEstudiante
                && a.IdClase == asistencia.IdClase
                && a.Fecha.Date == asistencia.Fecha.Date);

        if (existe)
            return BadRequest("Ya existe una asistencia registrada para este estudiante en esta fecha");

        asistencia.HoraRegistro = DateTime.Now.TimeOfDay;
        _context.Asistencias.Add(asistencia);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Asistencia registrada", id = asistencia.IdAsistencia });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAsistencia(int id, Asistencia asistencia)
    {
        if (id != asistencia.IdAsistencia)
            return BadRequest();

        _context.Entry(asistencia).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Asistencia actualizada" });
    }

    [HttpPost("justificar/{id}")]
    public async Task<IActionResult> JustificarAsistencia(int id, [FromBody] string justificacion)
    {
        var asistencia = await _context.Asistencias.FindAsync(id);
        if (asistencia == null)
            return NotFound();

        asistencia.Estado = "Justificado";
        asistencia.Justificacion = justificacion;
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Asistencia justificada" });
    }
}