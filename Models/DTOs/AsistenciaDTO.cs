namespace SistemaAcademicoINA.Models.DTOs;

public class AsistenciaEstudianteDTO
{
    public int IdEstudiante { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente";
    public TimeSpan? HoraRegistro { get; set; }
    public string? Observaciones { get; set; }
}

public class RegistrarAsistenciaDTO
{
    public int IdEstudiante { get; set; }
    public int IdClase { get; set; }
    public int? IdMateria { get; set; }
    public int IdDocente { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "Presente";
    public TimeSpan? HoraRegistro { get; set; }
    public int? MinutosTarde { get; set; }
    public string? Observaciones { get; set; }
}

public class AsistenciaDetalleDTO
{
    public int IdAsistencia { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public TimeSpan HoraRegistro { get; set; }
    public int? MinutosTarde { get; set; }
    public string? Justificacion { get; set; }
    public string? JustificadoPor { get; set; }
    public DateTime? FechaJustificacion { get; set; }
    public string? Observaciones { get; set; }
}

public class AsistenciaResumenDTO
{
    public int Periodo { get; set; }
    public int TotalDias { get; set; }
    public int Presentes { get; set; }
    public int Ausencias { get; set; }
    public int Tardanzas { get; set; }
    public int Justificadas { get; set; }
    public decimal PorcentajeAsistencia { get; set; }
}

public class JustificarAsistenciaDTO
{
    public int IdAsistencia { get; set; }
    public string TipoJustificacion { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string SolicitadoPor { get; set; } = string.Empty;
    public string? DocumentoAdjunto { get; set; }
    public string JustificadoPor { get; set; } = string.Empty;
}