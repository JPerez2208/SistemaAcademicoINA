using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditoriaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuditoriaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/auditoria
    [HttpGet]
    public async Task<IActionResult> GetAuditoria()
    {
        try
        {
            // Simular datos de auditoría
            var auditoria = new[]
            {
                new { Accion = "Login", Usuario = "admin", Fecha = DateTime.Now.AddDays(-1), Detalle = "Inicio de sesion exitoso" },
                new { Accion = "Crear", Usuario = "DIR001", Fecha = DateTime.Now.AddDays(-2), Detalle = "Aspirante aprobado" },
                new { Accion = "Actualizar", Usuario = "REG001", Fecha = DateTime.Now.AddDays(-3), Detalle = "Estudiante actualizado" },
                new { Accion = "Eliminar", Usuario = "admin", Fecha = DateTime.Now.AddDays(-4), Detalle = "Usuario desactivado" }
            };
            return Ok(auditoria);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al obtener auditoria", error = ex.Message });
        }
    }
}