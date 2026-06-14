using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;
using System.Security.Cryptography;
using System.Text;

namespace SistemaAcademicoINA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsuariosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Rol)
            .ToListAsync();
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
            return NotFound();
        return Ok(usuario);
    }

    [HttpPost]
    public async Task<ActionResult<Usuario>> PostUsuario([FromBody] UsuarioRequest request)
    {
        try
        {
            Console.WriteLine("======================================");
            Console.WriteLine("CREANDO NUEVO USUARIO");
            Console.WriteLine($"Codigo: '{request.Codigo}'");
            Console.WriteLine($"Nombres: '{request.Nombres}'");
            Console.WriteLine($"Apellidos: '{request.Apellidos}'");
            Console.WriteLine($"Correo: '{request.Correo}'");
            Console.WriteLine($"RolId: {request.RolId}");
            Console.WriteLine($"Contrasena longitud: {request.Contrasena?.Length ?? 0}");

            // Encriptar contraseña
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(request.Contrasena);
            var hashBytes = md5.ComputeHash(inputBytes);
            var contrasenaEncriptada = Convert.ToHexString(hashBytes).ToLower();
            Console.WriteLine($"Contraseña encriptada: {contrasenaEncriptada}");

            var usuario = new Usuario
            {
                Codigo = request.Codigo,
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Correo = request.Correo,
                Contrasena = contrasenaEncriptada,
                RolId = request.RolId,
                Estado = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            Console.WriteLine("USUARIO CREADO EXITOSAMENTE!");
            Console.WriteLine("======================================");

            return Ok(new { mensaje = "Usuario creado correctamente", id = usuario.IdUsuario });
        }
        catch (DbUpdateException dbEx)
        {
            var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
            Console.WriteLine($"ERROR DE BD: {innerMessage}");
            return StatusCode(500, new { mensaje = "Error de base de datos", detalle = innerMessage });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR GENERAL: {ex.Message}");
            Console.WriteLine($"STACK: {ex.StackTrace}");
            return StatusCode(500, new { mensaje = "Error al crear usuario", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutUsuario(int id, [FromBody] UsuarioRequest request)
    {
        var usuarioExistente = await _context.Usuarios.FindAsync(id);
        if (usuarioExistente == null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        usuarioExistente.Codigo = request.Codigo;
        usuarioExistente.Nombres = request.Nombres;
        usuarioExistente.Apellidos = request.Apellidos;
        usuarioExistente.Correo = request.Correo;
        usuarioExistente.RolId = request.RolId;

        if (!string.IsNullOrEmpty(request.Contrasena))
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(request.Contrasena);
            var hashBytes = md5.ComputeHash(inputBytes);
            usuarioExistente.Contrasena = Convert.ToHexString(hashBytes).ToLower();
        }

        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Usuario actualizado correctamente" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        usuario.Estado = false;
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Usuario desactivado correctamente" });
    }
}

public class UsuarioRequest
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string Contrasena { get; set; } = string.Empty;
    public int RolId { get; set; }
}