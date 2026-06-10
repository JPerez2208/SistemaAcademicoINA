using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("clases")]
public class Clase
{
    [Key]
    [Column("id_clase")]
    public int IdClase { get; set; }

    [Column("id_nivel")]
    public int IdNivel { get; set; }

    [Column("id_grado")]
    public int IdGrado { get; set; }

    [Column("id_especialidad")]
    public int? IdEspecialidad { get; set; }

    [Column("nombre_clase")]
    public string NombreClase { get; set; } = string.Empty;

    [Column("seccion")]
    public string Seccion { get; set; } = string.Empty;

    [Column("grupo")]
    public string? Grupo { get; set; }

    [Column("anio_lectivo_actual")]
    public int? AnioLectivoActual { get; set; }

    [Column("promocion_automatica")]
    public bool PromocionAutomatica { get; set; } = true;

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [ForeignKey("IdNivel")]
    public virtual NivelAcademico? Nivel { get; set; }

    [ForeignKey("IdGrado")]
    public virtual Grado? Grado { get; set; }

    [ForeignKey("IdEspecialidad")]
    public virtual Especialidad? Especialidad { get; set; }
}