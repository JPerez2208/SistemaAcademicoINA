using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Data;
using SistemaAcademicoINA.Models.Entities;
using System.Security.Cryptography;
using System.Text;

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

    // GET: api/aspirantes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Aspirante>>> GetAspirantes()
    {
        try
        {
            var aspirantes = await _context.Aspirantes
                .OrderByDescending(a => a.FechaSolicitud)
                .ToListAsync();
            return Ok(aspirantes);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al obtener aspirantes", error = ex.Message });
        }
    }

    // GET: api/aspirantes/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Aspirante>> GetAspirante(int id)
    {
        var aspirante = await _context.Aspirantes.FindAsync(id);
        if (aspirante == null)
            return NotFound();
        return aspirante;
    }

    // POST: api/aspirantes
    [HttpPost]
    public async Task<ActionResult<Aspirante>> PostAspirante(Aspirante aspirante)
    {
        try
        {
            aspirante.FechaSolicitud = DateTime.Now;
            aspirante.EstadoSolicitud = "Pendiente";
            _context.Aspirantes.Add(aspirante);
            await _context.SaveChangesAsync();
            return Ok(aspirante);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al crear aspirante", error = ex.Message });
        }
    }

    // POST: api/aspirantes/sp_registrar_nota_examen
    [HttpPost("sp_registrar_nota_examen")]
    public async Task<IActionResult> RegistrarNotaExamen([FromBody] RegistrarNotaExamenRequest request)
    {
        try
        {
            var aspirante = await _context.Aspirantes.FindAsync(request.p_id_aspirante);
            if (aspirante == null)
                return NotFound(new { mensaje = "Aspirante no encontrado" });

            if (request.p_nota_examen < 0 || request.p_nota_examen > 10)
                return BadRequest(new { mensaje = "La nota debe estar entre 0 y 10" });

            aspirante.NotaExamen = request.p_nota_examen;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Nota registrada correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al registrar nota", error = ex.Message });
        }
    }

    // PUT: api/aspirantes/registrar-estudiante
    [HttpPut("registrar-estudiante")]
    public async Task<IActionResult> RegistrarEstudiante([FromBody] RegistrarEstudianteRequest request)
    {
        try
        {
            var aspirante = await _context.Aspirantes.FindAsync(request.IdAspirante);
            if (aspirante == null)
                return NotFound(new { mensaje = "Aspirante no encontrado" });

            if (request.NotaExamen < 0 || request.NotaExamen > 10)
                return BadRequest(new { mensaje = "La nota debe estar entre 0 y 10" });

            // Actualizar aspirante
            aspirante.EstadoSolicitud = "Aprobado";
            aspirante.FechaAprobacion = DateTime.Now;
            aspirante.AprobadoPor = request.AprobadoPor;
            aspirante.EspecialidadAspira = request.IdEspecialidad;

            // Actualizar cupo
            var cupo = await _context.CuposEspecialidades
                .FirstOrDefaultAsync(c => c.IdEspecialidad == request.IdEspecialidad
                    && c.Seccion == request.Seccion
                    && c.AnioLectivo == DateTime.Now.Year);

            if (cupo != null)
            {
                cupo.CuposOcupados++;
            }

            // Crear estudiante
            var ultimoEstudiante = await _context.Estudiantes
                .OrderByDescending(e => e.IdEstudiante)
                .FirstOrDefaultAsync();

            int nuevoId = (ultimoEstudiante?.IdEstudiante ?? 0) + 1;
            var codigoEstudiante = $"{DateTime.Now.Year}-{nuevoId.ToString().PadLeft(5, '0')}-INA";

            var estudiante = new Estudiante
            {
                Nombres = aspirante.Nombres,
                Apellidos = aspirante.Apellidos,
                CodigoEstudiante = codigoEstudiante,
                Dui = aspirante.Dui,
                Nie = aspirante.Nie,
                IdClase = request.IdClaseAsignada,
                AnoIngreso = DateTime.Now.Year,
                FechaMatricula = DateTime.Now,
                Estado = true,
                IdAspiranteOrigen = aspirante.IdAspirante,
                CorreoEstudiante = aspirante.Correo
            };

            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();

            // ========== CREAR USUARIO AUTOMATICAMENTE ==========
            if (!string.IsNullOrEmpty(aspirante.Correo))
            {
                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Correo == aspirante.Correo || u.Codigo == codigoEstudiante);

                if (usuarioExistente == null)
                {
                    var contrasenaDefault = "123456";
                    using var md5 = MD5.Create();
                    var inputBytes = Encoding.UTF8.GetBytes(contrasenaDefault);
                    var hashBytes = md5.ComputeHash(inputBytes);
                    var contrasenaEncriptada = Convert.ToHexString(hashBytes).ToLower();

                    var nuevoUsuario = new Usuario
                    {
                        Codigo = codigoEstudiante,
                        Nombres = aspirante.Nombres,
                        Apellidos = aspirante.Apellidos,
                        Correo = aspirante.Correo,
                        Contrasena = contrasenaEncriptada,
                        RolId = 7,
                        Estado = true
                    };

                    _context.Usuarios.Add(nuevoUsuario);
                    await _context.SaveChangesAsync();

                    Console.WriteLine($"Usuario creado: Email={aspirante.Correo}, Codigo={codigoEstudiante}, Password=123456");
                }
            }

            return Ok(new
            {
                mensaje = "Estudiante registrado exitosamente",
                estudianteId = estudiante.IdEstudiante,
                codigoEstudiante = estudiante.CodigoEstudiante
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al registrar estudiante", error = ex.Message });
        }
    }

    // PUT: api/aspirantes/rechazar/{id}
    [HttpPut("rechazar/{id}")]
    public async Task<IActionResult> RechazarAspirante(int id, [FromBody] RechazarAspiranteDTO dto)
    {
        try
        {
            var aspirante = await _context.Aspirantes.FindAsync(id);
            if (aspirante == null)
                return NotFound(new { mensaje = "Aspirante no encontrado" });

            if (aspirante.EstadoSolicitud == "Aprobado")
                return BadRequest(new { mensaje = "No se puede rechazar un aspirante que ya fue aprobado" });

            aspirante.EstadoSolicitud = "Rechazado";
            aspirante.FechaAprobacion = DateTime.Now;
            aspirante.AprobadoPor = dto.RechazadoPor;
            aspirante.Observaciones = dto.Motivo;

            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Aspirante rechazado correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al rechazar aspirante", error = ex.Message });
        }
    }

    // PUT: api/aspirantes/espera/{id}
    [HttpPut("espera/{id}")]
    public async Task<IActionResult> PonerEnEspera(int id, [FromBody] EsperaAspiranteDTO dto)
    {
        try
        {
            var aspirante = await _context.Aspirantes.FindAsync(id);
            if (aspirante == null)
                return NotFound(new { mensaje = "Aspirante no encontrado" });

            if (aspirante.EstadoSolicitud == "Aprobado")
                return BadRequest(new { mensaje = "No se puede poner en espera un aspirante aprobado" });

            aspirante.EstadoSolicitud = "En Espera";
            aspirante.FechaEntrevista = DateTime.Now;
            aspirante.EntrevistadoPor = dto.EntrevistadoPor;
            aspirante.ObservacionesEntrevista = dto.Observacion;

            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Aspirante puesto en lista de espera" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al poner en espera", error = ex.Message });
        }
    }

    // GET: api/aspirantes/cupos
    [HttpGet("cupos")]
    public async Task<IActionResult> GetCupos()
    {
        try
        {
            var cupos = await _context.CuposEspecialidades
                .OrderBy(c => c.IdEspecialidad)
                .ThenBy(c => c.Seccion)
                .ToListAsync();
            return Ok(cupos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al obtener cupos", error = ex.Message });
        }
    }

    // PUT: api/aspirantes/cupos/{id}
    [HttpPut("cupos/{id}")]
    public async Task<IActionResult> ActualizarCupo(int id, [FromBody] ActualizarCupoRequest request)
    {
        try
        {
            var cupo = await _context.CuposEspecialidades.FindAsync(id);
            if (cupo == null)
                return NotFound(new { mensaje = "Cupo no encontrado" });

            cupo.CuposTotales = request.CuposTotales;
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Cupo actualizado correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al actualizar cupo", error = ex.Message });
        }
    }

    // DELETE: api/aspirantes/cupos/{id}
    [HttpDelete("cupos/{id}")]
    public async Task<IActionResult> EliminarCupo(int id)
    {
        try
        {
            var cupo = await _context.CuposEspecialidades.FindAsync(id);
            if (cupo == null)
                return NotFound(new { mensaje = "Cupo no encontrado" });

            _context.CuposEspecialidades.Remove(cupo);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Cupo eliminado correctamente" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al eliminar cupo", error = ex.Message });
        }
    }

    // POST: api/aspirantes/cupos
    [HttpPost("cupos")]
    public async Task<IActionResult> CrearCupo([FromBody] CrearCupoRequest request)
    {
        try
        {
            var existe = await _context.CuposEspecialidades
                .AnyAsync(c => c.IdEspecialidad == request.IdEspecialidad
                    && c.Seccion == request.Seccion
                    && c.AnioLectivo == DateTime.Now.Year);

            if (existe)
                return BadRequest(new { mensaje = "Ya existe un cupo para esta especialidad y seccion" });

            var cupo = new CuposEspecialidad
            {
                IdEspecialidad = request.IdEspecialidad,
                Seccion = request.Seccion,
                CuposTotales = request.CuposTotales,
                CuposOcupados = 0,
                AnioLectivo = DateTime.Now.Year
            };

            _context.CuposEspecialidades.Add(cupo);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Cupo creado correctamente", cupo });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensaje = "Error al crear cupo", error = ex.Message });
        }
    }
}

// Request DTOs
public class RegistrarEstudianteRequest
{
    public int IdAspirante { get; set; }
    public decimal NotaExamen { get; set; }
    public int IdEspecialidad { get; set; }
    public string Seccion { get; set; } = string.Empty;
    public int IdClaseAsignada { get; set; }
    public string AprobadoPor { get; set; } = string.Empty;
}

public class RegistrarNotaExamenRequest
{
    public int p_id_aspirante { get; set; }
    public decimal p_nota_examen { get; set; }
}

public class RechazarAspiranteDTO
{
    public string RechazadoPor { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
}

public class EsperaAspiranteDTO
{
    public string EntrevistadoPor { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
}

public class ActualizarCupoRequest
{
    public int CuposTotales { get; set; }
}

public class CrearCupoRequest
{
    public int IdEspecialidad { get; set; }
    public string Seccion { get; set; } = string.Empty;
    public int CuposTotales { get; set; }
}