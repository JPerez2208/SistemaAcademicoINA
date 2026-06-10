using Microsoft.AspNetCore.Mvc;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InfoController : ControllerBase
{
    [HttpGet]
    public IActionResult GetInfo()
    {
        return Ok(new
        {
            Nombre = "Sistema Academico INA",
            Version = "1.0.0",
            Framework = ".NET 8.0",
            Fecha = DateTime.Now,
            Estado = "Funcionando"
        });
    }
}