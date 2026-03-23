using Microsoft.EntityFrameworkCore;
using Prueba_Upscale.Models.Entities;

namespace Prueba_Upscale.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>()
            .HasIndex(u => u.DocumentNumber)
            .IsUnique();
    }
}
