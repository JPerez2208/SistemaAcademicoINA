using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public NotasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("finales/{anioLectivo}")]
    public async Task<ActionResult<IEnumerable<ResultadoFinal>>> GetNotasFinales(int anioLectivo)
    {
        var notas = await _context.ResultadosFinales
            .Where(rf => rf.AnioLectivo == anioLectivo)
            .ToListAsync();
        return Ok(notas);
    }
}