using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;
using SistemaAcademicoINA.Models.DTOs;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO login)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Codigo == login.Codigo && u.Estado);

        if (usuario == null)
            return Unauthorized(new { mensaje = "Usuario no encontrado" });

        if (usuario.Contrasena != login.Contrasena)
            return Unauthorized(new { mensaje = "Contraseña incorrecta" });

        return Ok(new LoginResponseDTO
        {
            IdUsuario = usuario.IdUsuario,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            Codigo = usuario.Codigo,
            Rol = "",
            Token = "token_temp",
            Expiracion = DateTime.Now.AddHours(8)
        });
    }
}