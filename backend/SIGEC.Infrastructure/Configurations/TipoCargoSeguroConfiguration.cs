using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoCargoSeguroConfiguration : IEntityTypeConfiguration<TipoCargoSeguro>
{
    public void Configure(EntityTypeBuilder<TipoCargoSeguro> builder)
    {
        builder.ToTable("TiposCargoSeguro");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.EsSeguro).HasDefaultValue(false);
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposCargoSeguro());
    }
}
