using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("estudiantes")]
public class Estudiante
{
    [Key]
    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Column("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Column("codigo_estudiante")]
    public string CodigoEstudiante { get; set; } = string.Empty;

    [Column("dui")]
    public string? Dui { get; set; }

    [Column("nie")]
    public string? Nie { get; set; }

    [Column("correo_estudiante")]
    public string? CorreoEstudiante { get; set; }

    [Column("estado")]
    public bool Estado { get; set; } = true;
}