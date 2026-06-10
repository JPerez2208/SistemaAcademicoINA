using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("inscripciones")]
public class Inscripcion
{
    [Key]
    [Column("id_inscripciones")]
    public int IdInscripciones { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("id_clase")]
    public int IdClase { get; set; }

    [Column("anio_lectivo")]
    public int AnioLectivo { get; set; }

    [Column("fecha_inscripcion")]
    public DateTime? FechaInscripcion { get; set; }

    [Column("fecha_matricula")]
    public DateTime? FechaMatricula { get; set; }

    [Column("tipo_inscripcion")]
    public string TipoInscripcion { get; set; } = "Nuevo Ingreso";

    [Column("estado_inscripcion")]
    public string EstadoInscripcion { get; set; } = "Pendiente";

    [Column("estado_aprobacion")]
    public string EstadoAprobacion { get; set; } = "Pendiente";

    [Column("numero_expediente")]
    public string? NumeroExpediente { get; set; }

    [Column("numero_carnet")]
    public string? NumeroCarnet { get; set; }

    [ForeignKey("IdEstudiante")]
    public virtual Estudiante? Estudiante { get; set; }

    [ForeignKey("IdClase")]
    public virtual Clase? Clase { get; set; }
}