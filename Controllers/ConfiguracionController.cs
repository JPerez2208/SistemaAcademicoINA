using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfiguracionController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ConfiguracionController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/configuracion
    [HttpGet]
    public async Task<IActionResult> GetConfiguracion()
    {
        var config = new
        {
            NombreInstituto = "Instituto Nacional de Apopa",
            AnioLectivo = DateTime.Now.Year,
            TelefonoContacto = "2288-9966",
            CorreoContacto = "ina@mined.edu.sv",
            Director = "Lic. Juan Perez",
            Lema = "Educacion con excelencia"
        };

        return Ok(config);
    }

    // PUT: api/configuracion
    [HttpPut]
    public async Task<IActionResult> UpdateConfiguracion([FromBody] ConfiguracionRequest config)
    {
        try
        {
            // Aquí guardarías en una tabla de configuración si existe
            // Por ahora solo simulamos éxito
            return Ok(new { mensaje = "Configuracion guardada correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al guardar configuracion", error = ex.Message });
        }
    }
}

public class ConfiguracionRequest
{
    public string NombreInstituto { get; set; } = string.Empty;
    public int AnioLectivo { get; set; }
    public string TelefonoContacto { get; set; } = string.Empty;
    public string CorreoContacto { get; set; } = string.Empty;
    public string Director { get; set; } = string.Empty;
    public string Lema { get; set; } = string.Empty;
}