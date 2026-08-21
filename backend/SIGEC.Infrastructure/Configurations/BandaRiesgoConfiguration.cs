using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class BandaRiesgoConfiguration : IEntityTypeConfiguration<BandaRiesgo>
{
    public void Configure(EntityTypeBuilder<BandaRiesgo> builder)
    {
        builder.ToTable("BandasRiesgo", t =>
        {
            t.HasCheckConstraint("CK_BandasRiesgo_Rango", "[PorcentajeDesde] < [PorcentajeHasta]");
            t.HasCheckConstraint("CK_BandasRiesgo_Decision", "[Decision] BETWEEN 1 AND 3");
        });
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Nombre).HasMaxLength(80).IsRequired();
        builder.Property(b => b.PorcentajeDesde).HasColumnType("decimal(9,4)");
        builder.Property(b => b.PorcentajeHasta).HasColumnType("decimal(9,4)");
        builder.Property(b => b.Color).HasMaxLength(20);

        builder.HasIndex(b => b.ModeloScoringId);

        builder
            .HasOne(b => b.ModeloScoring)
            .WithMany(m => m.BandasRiesgo)
            .HasForeignKey(b => b.ModeloScoringId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(SeedData.BandasRiesgo());
    }
}
