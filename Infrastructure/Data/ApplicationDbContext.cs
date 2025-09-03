using Domain.BaseAbstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    
        // Configuração básica para BaseEntity (sem query filter global)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                // Configurar Id como chave primária
                modelBuilder.Entity(entityType.ClrType).HasKey("Id");
            }
        }
    
        // Configurações específicas
        ConfigureUser(modelBuilder);
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        var userEntity = modelBuilder.Entity<User>();
    
        userEntity.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("Email");
        });
    
        userEntity.OwnsOne(u => u.Password, password =>
        {
            password.Property(p => p.Value).HasColumnName("Password");
        });
    }
}