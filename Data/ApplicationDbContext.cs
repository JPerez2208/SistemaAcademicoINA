using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Usuarios y Roles
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Rol> Roles { get; set; }

    // Aspirantes y Estudiantes
    public DbSet<Aspirante> Aspirantes { get; set; }
    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Inscripcion> Inscripciones { get; set; }

    // Docentes
    public DbSet<Docente> Docentes { get; set; }
    public DbSet<DocenteMateria> DocenteMaterias { get; set; }

    // Clases y Materias
    public DbSet<Clase> Clases { get; set; }
    public DbSet<Materia> Materias { get; set; }
    public DbSet<Grado> Grados { get; set; }
    public DbSet<NivelAcademico> NivelesAcademicos { get; set; }
    public DbSet<Especialidad> Especialidades { get; set; }

    // Horarios
    public DbSet<Horario> Horarios { get; set; }

    // Notas
    public DbSet<ResultadoPeriodo> ResultadosPeriodos { get; set; }
    public DbSet<ResultadoFinal> ResultadosFinales { get; set; }

    // Asistencias
    public DbSet<Asistencia> Asistencias { get; set; }

    // Periodos
    public DbSet<PeriodoAcademico> PeriodosAcademicos { get; set; }

    // Personas y Relaciones
    public DbSet<Persona> Personas { get; set; }
    public DbSet<RelacionFamiliar> RelacionesFamiliares { get; set; }

    // Cupos Especialidad
    public DbSet<CuposEspecialidad> CuposEspecialidades { get; set; }

    // Actividades y Calificaciones
    public DbSet<Actividad> Actividades { get; set; }
    public DbSet<CalificacionActividad> CalificacionesActividades { get; set; }

    // Faltas y Amonestaciones
    public DbSet<FaltaAmonestacion> FaltasAmonestaciones { get; set; }

    // Auditoria
    public DbSet<AuditoriaNota> AuditoriaNotas { get; set; }

    //Notificaciones
    public DbSet<Notificacion> Notificaciones { get; set; }
    public DbSet<CorreoProgramado> CorreosProgramados { get; set; }

    public DbSet<AvisoInterno> AvisosInternos { get; set; }

    public DbSet<RecuperacionContrasena> RecuperacionesContrasena { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Índices únicos existentes
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Codigo).IsUnique();
        modelBuilder.Entity<Estudiante>().HasIndex(e => e.CodigoEstudiante).IsUnique();
        modelBuilder.Entity<Docente>().HasIndex(d => d.CodigoDocente).IsUnique();

        modelBuilder.Entity<ResultadoPeriodo>()
            .HasIndex(rp => new { rp.IdEstudiante, rp.IdMateria, rp.IdPeriodo })
            .IsUnique();

        modelBuilder.Entity<ResultadoFinal>()
            .HasIndex(rf => new { rf.IdEstudiante, rf.IdMateria, rf.AnioLectivo })
            .IsUnique();

        modelBuilder.Entity<RelacionFamiliar>()
            .HasIndex(rf => new { rf.IdEstudiante, rf.IdPersona })
            .IsUnique();

        modelBuilder.Entity<DocenteMateria>()
            .HasIndex(dm => new { dm.IdDocente, dm.IdMateria, dm.IdClase, dm.AnioLectivo })
            .IsUnique();

        modelBuilder.Entity<Horario>()
            .HasIndex(h => new { h.IdClase, h.DiaSemana, h.HoraInicio })
            .IsUnique();

        // Configuraciones adicionales para Aspirante
        modelBuilder.Entity<Aspirante>()
            .Property(a => a.NotaExamen)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Aspirante>()
            .Property(a => a.PromedioAnterior)
            .HasPrecision(5, 2);

        // Configuraciones para ResultadoPeriodo
        modelBuilder.Entity<ResultadoPeriodo>()
            .Property(rp => rp.NotaAcumulada)
            .HasPrecision(5, 2);

        // Configuraciones para ResultadoFinal
        modelBuilder.Entity<ResultadoFinal>()
            .Property(rf => rf.NotaFinal)
            .HasPrecision(5, 2);

        // Relaciones de Horario
        modelBuilder.Entity<Horario>()
            .HasOne(h => h.Clase)
            .WithMany()
            .HasForeignKey(h => h.IdClase)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Horario>()
            .HasOne(h => h.Materia)
            .WithMany()
            .HasForeignKey(h => h.IdMateria)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Horario>()
            .HasOne(h => h.Docente)
            .WithMany()
            .HasForeignKey(h => h.IdDocente)
            .OnDelete(DeleteBehavior.Restrict);

        // Relaciones de Aspirante con Especialidad
        modelBuilder.Entity<Aspirante>()
            .HasOne(a => a.Especialidad)
            .WithMany()
            .HasForeignKey(a => a.EspecialidadAspira)
            .OnDelete(DeleteBehavior.SetNull);

        // Relaciones de Estudiante con Clase y Aspirante
        modelBuilder.Entity<Estudiante>()
            .HasOne(e => e.Clase)
            .WithMany()
            .HasForeignKey(e => e.IdClase)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Estudiante>()
            .HasOne(e => e.AspiranteOrigen)
            .WithMany()
            .HasForeignKey(e => e.IdAspiranteOrigen)
            .OnDelete(DeleteBehavior.SetNull);

        // Relaciones de Inscripcion
        modelBuilder.Entity<Inscripcion>()
            .HasOne(i => i.Estudiante)
            .WithMany()
            .HasForeignKey(i => i.IdEstudiante)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Inscripcion>()
            .HasOne(i => i.Clase)
            .WithMany()
            .HasForeignKey(i => i.IdClase)
            .OnDelete(DeleteBehavior.Restrict);
    }

}