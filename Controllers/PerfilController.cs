using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;
using System.Security.Cryptography;
using System.Text;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerfilController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PerfilController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/perfil/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPerfil(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        return Ok(new
        {
            usuario.IdUsuario,
            usuario.Codigo,
            usuario.Nombres,
            usuario.Apellidos,
            usuario.Correo,
            usuario.Estado,
            Rol = usuario.Rol?.NombreRol
        });
    }

    // PUT: api/perfil/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePerfil(int id, [FromBody] UpdatePerfilRequest request)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        usuario.Nombres = request.Nombres;
        usuario.Apellidos = request.Apellidos;
        usuario.Correo = request.Correo;

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Perfil actualizado correctamente" });
    }

    // PUT: api/perfil/cambiar-password/{id}
    [HttpPut("cambiar-password/{id}")]
    public async Task<IActionResult> CambiarPassword(int id, [FromBody] CambiarPasswordRequest request)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        // Encriptar contraseña actual para comparar
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(request.Actual);
        var hashBytes = md5.ComputeHash(inputBytes);
        var hashedActual = Convert.ToHexString(hashBytes).ToLower();

        if (usuario.Contrasena != hashedActual && usuario.Contrasena != request.Actual)
        {
            return BadRequest(new { mensaje = "Contraseña actual incorrecta" });
        }

        // Encriptar nueva contraseña
        var newInputBytes = Encoding.UTF8.GetBytes(request.Nueva);
        var newHashBytes = md5.ComputeHash(newInputBytes);
        usuario.Contrasena = Convert.ToHexString(newHashBytes).ToLower();

        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Contraseña cambiada correctamente" });
    }
}

public class UpdatePerfilRequest
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Correo { get; set; }
}

public class CambiarPasswordRequest
{
    public string Actual { get; set; } = string.Empty;
    public string Nueva { get; set; } = string.Empty;
}