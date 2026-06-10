using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Tablas principales
    public DbSet<Aspirante> Aspirantes { get; set; }
    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Docente> Docentes { get; set; }
    public DbSet<Clase> Clases { get; set; }
    public DbSet<Materia> Materias { get; set; }
    public DbSet<Grado> Grados { get; set; }
    public DbSet<NivelAcademico> NivelesAcademicos { get; set; }
    public DbSet<Especialidad> Especialidades { get; set; }
    public DbSet<PeriodoAcademico> PeriodosAcademicos { get; set; }
    public DbSet<ResultadoPeriodo> ResultadosPeriodos { get; set; }
    public DbSet<ResultadoFinal> ResultadosFinales { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Inscripcion> Inscripciones { get; set; }
    public DbSet<Actividad> Actividades { get; set; }
    public DbSet<CalificacionActividad> CalificacionesActividades { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ResultadoPeriodo>()
            .HasIndex(rp => new { rp.IdEstudiante, rp.IdMateria, rp.IdPeriodo })
            .IsUnique();

        modelBuilder.Entity<ResultadoFinal>()
            .HasIndex(rf => new { rf.IdEstudiante, rf.IdMateria, rf.AnioLectivo })
            .IsUnique();

        modelBuilder.Entity<CalificacionActividad>()
            .HasIndex(ca => new { ca.IdActividad, ca.IdEstudiante })
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Codigo)
            .IsUnique();

        modelBuilder.Entity<Estudiante>()
            .HasIndex(e => e.CodigoEstudiante)
            .IsUnique();

        modelBuilder.Entity<Docente>()
            .HasIndex(d => d.CodigoDocente)
            .IsUnique();
    }
}