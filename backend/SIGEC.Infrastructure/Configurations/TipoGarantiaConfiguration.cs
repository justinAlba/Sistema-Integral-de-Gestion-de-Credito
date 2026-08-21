using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoGarantiaConfiguration : IEntityTypeConfiguration<TipoGarantia>
{
    public void Configure(EntityTypeBuilder<TipoGarantia> builder)
    {
        builder.ToTable("TiposGarantia");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.RequiereTasacion).HasDefaultValue(true);

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposGarantia());
    }
}
