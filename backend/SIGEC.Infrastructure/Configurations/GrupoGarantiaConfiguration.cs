using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class GrupoGarantiaConfiguration : IEntityTypeConfiguration<GrupoGarantia>
{
    public void Configure(EntityTypeBuilder<GrupoGarantia> builder)
    {
        builder.ToTable("GruposGarantia");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(g => g.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(g => g.Activo).HasDefaultValue(true);
        builder.Property(g => g.PuntajeScoring).HasColumnType("decimal(9,2)").HasDefaultValue(0);
        builder.Property(g => g.CoberturaMinima).HasColumnType("decimal(9,4)").HasDefaultValue(1.0000m);

        builder.HasIndex(g => g.Codigo).IsUnique();

        builder.HasData(SeedData.GruposGarantia());
    }
}
