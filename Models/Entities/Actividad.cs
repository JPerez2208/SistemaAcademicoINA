using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("actividades")]
public class Actividad
{
    [Key]
    [Column("id_actividad")]
    public int IdActividad { get; set; }

    [Column("id_materia")]
    public int IdMateria { get; set; }

    [Column("id_clase")]
    public int IdClase { get; set; }

    [Column("id_docente")]
    public int IdDocente { get; set; }

    [Column("nombre_actividad")]
    public string NombreActividad { get; set; } = string.Empty;

    [Column("tipo_actividad")]
    public string TipoActividad { get; set; } = string.Empty;

    [Column("ponderacion")]
    public decimal Ponderacion { get; set; }

    [Column("fecha_publicacion")]
    public DateTime FechaPublicacion { get; set; }

    [Column("fecha_limite")]
    public DateTime FechaLimite { get; set; }

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Column("estado")]
    public string Estado { get; set; } = "Activo";

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}