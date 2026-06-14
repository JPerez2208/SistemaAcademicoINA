using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultadosPeriodosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ResultadosPeriodosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/resultados-periodos/estudiante/{idEstudiante}/materia/{idMateria}
    [HttpGet("estudiante/{idEstudiante}/materia/{idMateria}")]
    public async Task<IActionResult> GetNotasByEstudianteMateria(int idEstudiante, int idMateria)
    {
        var notas = await _context.ResultadosPeriodos
            .Where(rp => rp.IdEstudiante == idEstudiante && rp.IdMateria == idMateria)
            .Select(rp => new
            {
                rp.IdPeriodo,
                rp.NotaAcumulada
            })
            .ToListAsync();

        return Ok(notas);
    }

    // POST: api/resultados-periodos
    [HttpPost]
    public async Task<IActionResult> PostResultadoPeriodo([FromBody] ResultadoPeriodoRequest request)
    {
        try
        {
            // Buscar si ya existe
            var existente = await _context.ResultadosPeriodos
                .FirstOrDefaultAsync(rp => rp.IdEstudiante == request.IdEstudiante
                    && rp.IdMateria == request.IdMateria
                    && rp.IdPeriodo == request.IdPeriodo);

            if (existente != null)
            {
                // Actualizar
                existente.NotaAcumulada = request.NotaAcumulada;
            }
            else
            {
                // Crear nuevo
                var nuevo = new ResultadoPeriodo
                {
                    IdEstudiante = request.IdEstudiante,
                    IdMateria = request.IdMateria,
                    IdClase = request.IdClase ?? 1,
                    IdPeriodo = request.IdPeriodo,
                    NotaAcumulada = request.NotaAcumulada
                };
                _context.ResultadosPeriodos.Add(nuevo);
            }

            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Nota guardada correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al guardar nota", error = ex.Message });
        }
    }
}

public class ResultadoPeriodoRequest
{
    public int IdEstudiante { get; set; }
    public int IdMateria { get; set; }
    public int? IdClase { get; set; }
    public int IdPeriodo { get; set; }
    public decimal NotaAcumulada { get; set; }
}