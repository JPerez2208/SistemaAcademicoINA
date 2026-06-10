using Microsoft.EntityFrameworkCore;
using SistemaAcademicoINA.Models.Entities;

namespace SistemaAcademicoINA.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aspirante> Aspirantes { get; set; }
    public DbSet<Estudiante> Estudiantes { get; set; }
}