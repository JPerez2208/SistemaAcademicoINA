namespace SistemaAcademicoINA.Models.DTOs;

public class RegistrarEstudianteDTO
{
    public int IdAspirante { get; set; }
    public decimal NotaExamen { get; set; }
    public int IdEspecialidad { get; set; }
    public string Seccion { get; set; } = string.Empty;
    public int IdClaseAsignada { get; set; }
    public string AprobadoPor { get; set; } = string.Empty;
}

public class RegistrarNotaExamenDTO
{
    public int IdAspirante { get; set; }
    public decimal NotaExamen { get; set; }
}

public class AsignarCuposDTO
{
    public int IdEspecialidad { get; set; }
    public int Cupos { get; set; }
}

public class AprobarAspiranteDTO
{
    public int IdAspirante { get; set; }
    public int IdClaseAsignada { get; set; }
    public string AprobadoPor { get; set; } = string.Empty;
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