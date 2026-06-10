using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("calificaciones_actividades")]
public class CalificacionActividad
{
    [Key]
    [Column("id_calificacion")]
    public int IdCalificacion { get; set; }

    [Column("id_actividad")]
    public int IdActividad { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("nota")]
    public decimal Nota { get; set; }

    [Column("observaciones")]
    public string? Observaciones { get; set; }

    [Column("registrado_por")]
    public int? RegistradoPor { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("IdActividad")]
    public virtual Actividad? Actividad { get; set; }

    [ForeignKey("IdEstudiante")]
    public virtual Estudiante? Estudiante { get; set; }
}