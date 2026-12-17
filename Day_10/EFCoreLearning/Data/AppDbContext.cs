using EFCoreLearning.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Data;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products", "dbo");
            entity.HasQueryFilter(p => !p.IsDeleted);
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name)
                .HasMaxLength(150)
                .IsRequired();
            entity.Property(p => p.Description)
                .HasMaxLength(500)
                .IsRequired(false);
            entity.Property(p => p.Price)
                .HasPrecision(18, 2)
                .IsRequired();
            entity.Property(p => p.Quantity)
                .IsRequired();
            entity.Property(p => p.Category)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(p => p.CreatedAt)
                .HasColumnType("datetimeoffset")
                .IsRequired();
            entity.Property(p => p.UpdatedAt)
                .HasColumnType("datetimeoffset")
                .IsRequired(false);
            entity.Property(p => p.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();
        });
    }
}