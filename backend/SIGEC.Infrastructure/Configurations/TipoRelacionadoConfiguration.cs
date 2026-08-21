using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoRelacionadoConfiguration : IEntityTypeConfiguration<TipoRelacionado>
{
    public void Configure(EntityTypeBuilder<TipoRelacionado> builder)
    {
        builder.ToTable("TiposRelacionado");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.ComputaIngresoPorDefecto).HasDefaultValue(true);
        builder.Property(t => t.EsUnicoPorSolicitud).HasDefaultValue(false);

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposRelacionado());
    }
}
