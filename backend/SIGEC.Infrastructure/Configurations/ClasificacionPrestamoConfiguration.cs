using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class ClasificacionPrestamoConfiguration : IEntityTypeConfiguration<ClasificacionPrestamo>
{
    public void Configure(EntityTypeBuilder<ClasificacionPrestamo> builder)
    {
        builder.ToTable("ClasificacionesPrestamo");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Activo).HasDefaultValue(true);
        builder.Property(c => c.PorcentajeProvision).HasColumnType("decimal(9,4)").HasDefaultValue(0);
        builder.Property(c => c.PorcentajeCubierto).HasColumnType("decimal(9,4)");

        builder.HasIndex(c => c.Codigo).IsUnique();

        builder.HasData(SeedData.ClasificacionesPrestamo());
    }
}
