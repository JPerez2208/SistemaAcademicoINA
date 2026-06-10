using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AspirantesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AspirantesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Aspirante>>> GetAspirantes()
    {
        return await _context.Aspirantes.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Aspirante>> GetAspirante(int id)
    {
        var aspirante = await _context.Aspirantes.FindAsync(id);
        if (aspirante == null)
            return NotFound();
        return aspirante;
    }

    [HttpPost]
    public async Task<ActionResult<Aspirante>> PostAspirante(Aspirante aspirante)
    {
        aspirante.FechaSolicitud = DateTime.Now;
        aspirante.EstadoSolicitud = "Pendiente";
        _context.Aspirantes.Add(aspirante);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAspirante), new { id = aspirante.IdAspirante }, aspirante);
    }
}