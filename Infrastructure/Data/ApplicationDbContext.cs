using System.Linq.Expressions;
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
    
        // Filtro global para soft delete
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var condition = Expression.Not(property);
                var lambda = Expression.Lambda(condition, parameter);
            
                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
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