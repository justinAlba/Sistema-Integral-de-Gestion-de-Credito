using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class DestinoCreditoConfiguration : IEntityTypeConfiguration<DestinoCredito>
{
    public void Configure(EntityTypeBuilder<DestinoCredito> builder)
    {
        builder.ToTable("DestinosCredito", t =>
        {
            // El tope real es configurable — PoliticaCredito.FactorDestinoMinimo/Maximo (Fase 23),
            // aplicado en CalculadoraFactorCapacidadDestino al derivar el valor. Un CHECK no puede
            // leer otra tabla, así que acá sólo queda un respaldo amplio contra datos corruptos.
            t.HasCheckConstraint("CK_DestinosCredito_Factor", "[FactorCapacidad] BETWEEN 0 AND 2");
        });
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(d => d.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Activo).HasDefaultValue(true);
        builder.Property(d => d.BienSeAprecia).HasDefaultValue(false);
        builder.Property(d => d.BienSeConsume).HasDefaultValue(false);
        builder.Property(d => d.SirveComoGarantia).HasDefaultValue(false);
        builder.Property(d => d.GeneraGastosRecurrentes).HasDefaultValue(false);
        builder.Property(d => d.EsProductivo).HasDefaultValue(false);
        builder.Property(d => d.EsDiscrecional).HasDefaultValue(false);
        builder.Property(d => d.RiesgoDeterioro).HasDefaultValue(false);
        builder.Property(d => d.PermiteReintegro).HasDefaultValue(false);
        builder.Property(d => d.FactorCapacidad).HasColumnType("decimal(9,4)").HasDefaultValue(1.0000m);
        builder.Property(d => d.RequiereGarantia).HasDefaultValue(false);
        builder.Property(d => d.RequiereSeguro).HasDefaultValue(false);
        builder.Property(d => d.RequiereEvidenciaUso).HasDefaultValue(false);
        builder.Property(d => d.PuntajeScoring).HasColumnType("decimal(9,2)").HasDefaultValue(0);

        builder.HasIndex(d => d.Codigo).IsUnique();

        builder.HasData(SeedData.DestinosCredito());
    }
}
