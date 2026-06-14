using Microsoft.AspNetCore.Mvc;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RespaldosController : ControllerBase
{
    // POST: api/respaldos
    [HttpPost]
    public async Task<IActionResult> CrearRespaldo()
    {
        try
        {
            // Simular creación de respaldo
            await Task.Delay(2000); // Simular trabajo
            return Ok(new { mensaje = "Respaldo creado correctamente", fecha = DateTime.Now, archivo = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.sql" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al crear respaldo", error = ex.Message });
        }
    }

    // GET: api/respaldos
    [HttpGet]
    public IActionResult GetRespaldos()
    {
        var respaldos = new[]
        {
            new { Nombre = "backup_20260610.sql", Fecha = DateTime.Now.AddDays(-2), Tamano = "2.5 MB" },
            new { Nombre = "backup_20260605.sql", Fecha = DateTime.Now.AddDays(-7), Tamano = "2.4 MB" },
            new { Nombre = "backup_20260530.sql", Fecha = DateTime.Now.AddDays(-12), Tamano = "2.3 MB" }
        };
        return Ok(respaldos);
    }
}