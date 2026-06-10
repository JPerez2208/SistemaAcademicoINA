using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("resultados_periodos")]
public class ResultadoPeriodo
{
    [Key]
    [Column("id_resultado_periodo")]
    public int IdResultadoPeriodo { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("id_materia")]
    public int IdMateria { get; set; }

    [Column("id_clase")]
    public int IdClase { get; set; }

    [Column("id_periodo")]
    public int IdPeriodo { get; set; }

    [Column("nota_acumulada")]
    public decimal NotaAcumulada { get; set; }

    [ForeignKey("IdEstudiante")]
    public virtual Estudiante? Estudiante { get; set; }

    [ForeignKey("IdMateria")]
    public virtual Materia? Materia { get; set; }

    [ForeignKey("IdPeriodo")]
    public virtual PeriodoAcademico? Periodo { get; set; }
}