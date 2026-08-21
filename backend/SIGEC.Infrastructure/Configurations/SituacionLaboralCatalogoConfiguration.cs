using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class SituacionLaboralCatalogoConfiguration : IEntityTypeConfiguration<SituacionLaboralCatalogo>
{
    public void Configure(EntityTypeBuilder<SituacionLaboralCatalogo> builder)
    {
        builder.ToTable("SituacionesLaborales");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Activo).HasDefaultValue(true);
        builder.Property(s => s.PuntajeScoring).HasColumnType("decimal(9,2)").HasDefaultValue(0);
        builder.Property(s => s.AniosMinimos).HasColumnType("decimal(9,2)");

        builder.HasIndex(s => s.Codigo).IsUnique();

        builder.HasData(SeedData.SituacionesLaborales());
    }
}
