using EstudoMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EstudoMVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Divida> Dividas => Set<Divida>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Divida>()
            .Property(d => d.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Divida>()
        .Property(d => d.ValorDivida)
        .HasPrecision(18, 2);
    }
}
