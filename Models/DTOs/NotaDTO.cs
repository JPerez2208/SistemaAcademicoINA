namespace SistemaAcademicoINA.Models.DTOs;

public class NotaFinalDTO
{
    public int IdEstudiante { get; set; }
    public string Estudiante { get; set; } = string.Empty;
    public string CodigoEstudiante { get; set; } = string.Empty;
    public string NombreMateria { get; set; } = string.Empty;
    public string TipoMateria { get; set; } = string.Empty;
    public decimal NotaFinal { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class NotaPeriodoDTO
{
    public int IdPeriodo { get; set; }
    public int NumeroPeriodo { get; set; }
    public string NombrePeriodo { get; set; } = string.Empty;
    public decimal NotaAcumulada { get; set; }
}

public class ActividadDTO
{
    public int IdActividad { get; set; }
    public string NombreActividad { get; set; } = string.Empty;
    public string TipoActividad { get; set; } = string.Empty;
    public decimal Ponderacion { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public DateTime FechaLimite { get; set; }
    public string? Descripcion { get; set; }
}

public class CalificacionActividadDTO
{
    public int IdCalificacion { get; set; }
    public int IdActividad { get; set; }
    public int IdEstudiante { get; set; }
    public string Estudiante { get; set; } = string.Empty;
    public decimal Nota { get; set; }
    public string? Observaciones { get; set; }
    public int? RegistradoPor { get; set; }
}

public class CuadroResumenDTO
{
    public int IdEstudiante { get; set; }
    public string CodigoEstudiante { get; set; } = string.Empty;
    public string Estudiante { get; set; } = string.Empty;
    public decimal? Matematica { get; set; }
    public decimal? Lenguaje { get; set; }
    public decimal? Ciencias { get; set; }
    public decimal? Ingles { get; set; }
    public decimal? Historia { get; set; }
    public decimal PromedioGeneral { get; set; }
    public string Condicion { get; set; } = string.Empty;
}