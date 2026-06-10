using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaAcademicoINA.Models.Entities;

[Table("docentes")]
public class Docente
{
    [Key]
    [Column("id_docente")]
    public int IdDocente { get; set; }

    [Column("codigo_docente")]
    public string CodigoDocente { get; set; } = string.Empty;

    [Column("nip")]
    public string? Nip { get; set; }

    [Column("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Column("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Column("dui")]
    public string? Dui { get; set; }

    [Column("nit")]
    public string? Nit { get; set; }

    [Column("pasaporte")]
    public string? Pasaporte { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("correo")]
    public string? Correo { get; set; }

    [Column("direccion")]
    public string? Direccion { get; set; }

    [Column("especialidad_docente")]
    public string? EspecialidadDocente { get; set; }

    [Column("tipo_docente")]
    public string TipoDocente { get; set; } = "Basica";

    [Column("id_especialidad")]
    public int? IdEspecialidad { get; set; }

    [Column("fecha_ingreso")]
    public DateTime? FechaIngreso { get; set; }

    [Column("tipo_contrato")]
    public string TipoContrato { get; set; } = "Planta";

    [Column("sueldo_base")]
    public decimal? SueldoBase { get; set; }

    [Column("valor_hora")]
    public decimal? ValorHora { get; set; }

    [Column("horas_asignadas")]
    public int? HorasAsignadas { get; set; }

    [Column("contrasena")]
    public string? Contrasena { get; set; }

    [Column("estado")]
    public bool Estado { get; set; } = true;

    [Column("situacion")]
    public string Situacion { get; set; } = "Activo";

    [Column("id_rol")]
    public int? IdRol { get; set; }

    [ForeignKey("IdEspecialidad")]
    public virtual Especialidad? Especialidad { get; set; }

    [ForeignKey("IdRol")]
    public virtual Rol? Rol { get; set; }
}