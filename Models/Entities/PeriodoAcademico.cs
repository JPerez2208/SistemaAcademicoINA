using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("periodos_academicos")]
public class PeriodoAcademico
{
    [Key]
    [Column("id_periodo")]
    public int IdPeriodo { get; set; }

    [Column("anio_lectivo")]
    public int AnioLectivo { get; set; }

    [Column("numero_periodo")]
    public int NumeroPeriodo { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("fecha_inicio")]
    public DateTime FechaInicio { get; set; }

    [Column("fecha_fin")]
    public DateTime FechaFin { get; set; }

    [Column("estado")]
    public string Estado { get; set; } = "Activo";
}