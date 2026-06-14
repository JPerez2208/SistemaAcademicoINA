using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JwtHelper _jwtHelper;

    public AuthController(ApplicationDbContext context, JwtHelper jwtHelper)
    {
        _context = context;
        _jwtHelper = jwtHelper;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO login)
    {
        Console.WriteLine($"=== INTENTO DE LOGIN ===");
        Console.WriteLine($"Correo/Codigo ingresado: {login.Codigo}");

        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u =>
                (u.Codigo == login.Codigo || u.Correo == login.Codigo)
                && u.Estado == true);

        if (usuario == null)
        {
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });
        }

        // Verificar contraseña
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(login.Contrasena);
        var hashBytes = md5.ComputeHash(inputBytes);
        var hashedPassword = Convert.ToHexString(hashBytes).ToLower();

        if (usuario.Contrasena != hashedPassword && usuario.Contrasena != login.Contrasena)
        {
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });
        }

        string nombreRol = usuario.Rol?.NombreRol ?? "Usuario";

        var token = _jwtHelper.GenerarToken(usuario.IdUsuario, usuario.Codigo, nombreRol);

        return Ok(new LoginResponseDTO
        {
            IdUsuario = usuario.IdUsuario,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            Codigo = usuario.Codigo,
            Correo = usuario.Correo,
            Rol = nombreRol,
            Token = token,
            Expiracion = DateTime.Now.AddHours(8)
        });
    }
}

public class LoginDTO
{
    public string Codigo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResponseDTO
{
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string Rol { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime Expiracion { get; set; }
}