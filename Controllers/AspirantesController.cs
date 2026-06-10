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
}