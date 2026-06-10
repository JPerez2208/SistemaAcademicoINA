using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("aspirantes")]
public class Aspirante
{
    [Key]
    [Column("id_aspirante")]
    public int IdAspirante { get; set; }

    [Column("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Column("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Column("dui")]
    public string? Dui { get; set; }

    [Column("nie")]
    public string? Nie { get; set; }

    [Column("correo")]
    public string? Correo { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("estado_solicitud")]
    public string EstadoSolicitud { get; set; } = "Pendiente";

    [Column("fecha_solicitud")]
    public DateTime FechaSolicitud { get; set; }
}