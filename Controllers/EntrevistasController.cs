using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntrevistasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EntrevistasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/entrevistas
    [HttpGet]
    public async Task<IActionResult> GetEntrevistas()
    {
        var entrevistas = await _context.Aspirantes
            .Where(a => a.EstadoSolicitud == "En Espera" && a.FechaEntrevista != null)
            .Select(a => new
            {
                Id = a.IdAspirante,
                Aspirante = a.Nombres + " " + a.Apellidos,
                FechaEntrevista = a.FechaEntrevista,
                Entrevistador = a.EntrevistadoPor,
                Observaciones = a.ObservacionesEntrevista,
                Estado = a.EstadoSolicitud
            })
            .ToListAsync();

        return Ok(entrevistas);
    }

    // POST: api/entrevistas/programar
    [HttpPost("programar")]
    public async Task<IActionResult> ProgramarEntrevista([FromBody] ProgramarEntrevistaRequest request)
    {
        var aspirante = await _context.Aspirantes.FindAsync(request.IdAspirante);
        if (aspirante == null)
            return NotFound(new { mensaje = "Aspirante no encontrado" });

        aspirante.FechaEntrevista = request.FechaEntrevista;
        aspirante.EntrevistadoPor = request.Entrevistador;
        aspirante.EstadoSolicitud = "En Espera";

        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Entrevista programada correctamente" });
    }

    // POST: api/entrevistas/registrar-resultado
    [HttpPost("registrar-resultado")]
    public async Task<IActionResult> RegistrarResultado([FromBody] RegistrarResultadoRequest request)
    {
        var aspirante = await _context.Aspirantes.FindAsync(request.IdAspirante);
        if (aspirante == null)
            return NotFound(new { mensaje = "Aspirante no encontrado" });

        aspirante.ObservacionesEntrevista = request.Observaciones;

        if (request.Aprobado)
        {
            aspirante.EstadoSolicitud = "Aprobado";
        }
        else
        {
            aspirante.EstadoSolicitud = "Rechazado";
            aspirante.Observaciones = request.MotivoRechazo;
        }

        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Resultado registrado correctamente" });
    }

    // GET: api/entrevistas/pendientes
    [HttpGet("pendientes")]
    public async Task<IActionResult> GetAspirantesPendientes()
    {
        var pendientes = await _context.Aspirantes
            .Where(a => a.EstadoSolicitud == "Pendiente")
            .Select(a => new
            {
                a.IdAspirante,
                a.Nombres,
                a.Apellidos,
                a.EspecialidadAspira,
                a.Correo,
                a.Telefono
            })
            .ToListAsync();

        return Ok(pendientes);
    }
}

public class ProgramarEntrevistaRequest
{
    public int IdAspirante { get; set; }
    public DateTime FechaEntrevista { get; set; }
    public string Entrevistador { get; set; } = string.Empty;
}

public class RegistrarResultadoRequest
{
    public int IdAspirante { get; set; }
    public bool Aprobado { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public string? MotivoRechazo { get; set; }
}