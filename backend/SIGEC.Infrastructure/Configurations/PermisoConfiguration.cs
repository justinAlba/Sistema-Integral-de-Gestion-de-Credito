using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("Permisos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Modulo).HasMaxLength(40).IsRequired();
        builder.Property(p => p.Descripcion).HasMaxLength(250);
        builder.Property(p => p.Activo).HasDefaultValue(true);

        builder.HasIndex(p => p.Codigo).IsUnique();
        builder.HasIndex(p => p.Modulo);

        builder.HasData(SeedData.Permisos());
    }
}
