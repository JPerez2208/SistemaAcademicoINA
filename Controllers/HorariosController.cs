using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorariosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HorariosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/horarios/estudiante/{idEstudiante}
    [HttpGet("estudiante/{idEstudiante}")]
    public async Task<ActionResult> GetHorarioByEstudiante(int idEstudiante)
    {
        var estudiante = await _context.Estudiantes
            .FirstOrDefaultAsync(e => e.IdEstudiante == idEstudiante);

        if (estudiante == null || estudiante.IdClase == null)
            return Ok(new List<object>());

        var horario = await _context.Horarios
            .Include(h => h.Materia)
            .Include(h => h.Docente)
            .Where(h => h.IdClase == estudiante.IdClase && h.Estado && h.AnioLectivo == DateTime.Now.Year)
            .OrderBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .Select(h => new
            {
                h.IdHorario,
                h.DiaSemana,
                h.HoraInicio,
                h.HoraFin,
                Materia = h.Materia != null ? h.Materia.NombreMateria : "Sin materia",
                Docente = h.Docente != null ? h.Docente.Nombres + " " + h.Docente.Apellidos : "Sin docente",
                h.Aula
            })
            .ToListAsync();

        return Ok(horario);
    }

    // GET: api/horarios/docente/{idDocente}
    [HttpGet("docente/{idDocente}")]
    public async Task<ActionResult> GetHorarioByDocente(int idDocente)
    {
        var horario = await _context.Horarios
            .Include(h => h.Materia)
            .Include(h => h.Clase)
            .Where(h => h.IdDocente == idDocente && h.Estado && h.AnioLectivo == DateTime.Now.Year)
            .OrderBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .Select(h => new
            {
                h.IdHorario,
                h.DiaSemana,
                h.HoraInicio,
                h.HoraFin,
                Materia = h.Materia != null ? h.Materia.NombreMateria : "Sin materia",
                Clase = h.Clase != null ? h.Clase.NombreClase : "Sin clase",
                h.Aula
            })
            .ToListAsync();

        return Ok(horario);
    }

    // GET: api/horarios/clase/{idClase}
    [HttpGet("clase/{idClase}")]
    public async Task<ActionResult> GetHorarioByClase(int idClase)
    {
        var horario = await _context.Horarios
            .Include(h => h.Materia)
            .Include(h => h.Docente)
            .Where(h => h.IdClase == idClase && h.Estado && h.AnioLectivo == DateTime.Now.Year)
            .OrderBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .Select(h => new
            {
                h.IdHorario,
                h.IdMateria,
                h.IdDocente,
                h.DiaSemana,
                h.HoraInicio,
                h.HoraFin,
                h.Aula,
                Materia = h.Materia != null ? h.Materia.NombreMateria : "Sin materia",
                Docente = h.Docente != null ? h.Docente.Nombres + " " + h.Docente.Apellidos : "Sin docente"
            })
            .ToListAsync();

        return Ok(horario);
    }

    // POST: api/horarios
    [HttpPost]
    public async Task<IActionResult> PostHorario([FromBody] HorarioRequest request)
    {
        try
        {
            // Verificar si ya existe un horario en ese día y hora
            var existe = await _context.Horarios
                .AnyAsync(h => h.IdClase == request.IdClase
                    && h.DiaSemana == request.DiaSemana
                    && h.HoraInicio == request.HoraInicio
                    && h.AnioLectivo == request.AnioLectivo);

            if (existe)
                return BadRequest(new { mensaje = "Ya existe un horario en este día y hora" });

            var horario = new Horario
            {
                IdClase = request.IdClase,
                IdMateria = request.IdMateria,
                IdDocente = request.IdDocente,
                DiaSemana = request.DiaSemana,
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin,
                Aula = request.Aula,
                AnioLectivo = request.AnioLectivo,
                Jornada = request.Jornada ?? "Matutina",
                Estado = true
            };

            _context.Horarios.Add(horario);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Horario creado correctamente", id = horario.IdHorario });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al crear horario", error = ex.Message });
        }
    }

    // DELETE: api/horarios/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHorario(int id)
    {
        var horario = await _context.Horarios.FindAsync(id);
        if (horario == null)
            return NotFound(new { mensaje = "Horario no encontrado" });

        horario.Estado = false;
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Horario eliminado correctamente" });
    }

    // PUT: api/horarios/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHorario(int id, [FromBody] HorarioRequest request)
    {
        var horario = await _context.Horarios.FindAsync(id);
        if (horario == null)
            return NotFound(new { mensaje = "Horario no encontrado" });

        horario.IdMateria = request.IdMateria;
        horario.IdDocente = request.IdDocente;
        horario.Aula = request.Aula;

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Horario actualizado correctamente" });
    }
}

public class HorarioRequest
{
    public int IdClase { get; set; }
    public int IdMateria { get; set; }
    public int IdDocente { get; set; }
    public string DiaSemana { get; set; } = string.Empty;
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string? Aula { get; set; }
    public int AnioLectivo { get; set; }
    public string? Jornada { get; set; }
}