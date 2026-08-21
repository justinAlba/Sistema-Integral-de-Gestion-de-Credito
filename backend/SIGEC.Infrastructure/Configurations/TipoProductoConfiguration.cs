using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoProductoConfiguration : IEntityTypeConfiguration<TipoProducto>
{
    public void Configure(EntityTypeBuilder<TipoProducto> builder)
    {
        builder.ToTable("TiposProducto", t =>
        {
            t.HasCheckConstraint("CK_TiposProducto_Montos", "[MontoMinimo] > 0 AND [MontoMaximo] >= [MontoMinimo]");
            t.HasCheckConstraint("CK_TiposProducto_Plazos", "[PlazoMinimoMeses] > 0 AND [PlazoMaximoMeses] >= [PlazoMinimoMeses]");
        });
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.MontoMinimo).HasColumnType("decimal(18,2)");
        builder.Property(t => t.MontoMaximo).HasColumnType("decimal(18,2)");
        builder.Property(t => t.TasaAnualDefecto).HasColumnType("decimal(9,4)");
        builder.Property(t => t.TasaMoratoriaDefecto).HasColumnType("decimal(9,4)").HasDefaultValue(0);
        builder.Property(t => t.ExigeGarantia).HasDefaultValue(false);
        builder.Property(t => t.AdmiteInicial).HasDefaultValue(false);
        builder.Property(t => t.PuntajeScoring).HasColumnType("decimal(9,2)").HasDefaultValue(0);

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposProducto());
    }
}
