using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class PoliticaCreditoConfiguration : IEntityTypeConfiguration<PoliticaCredito>
{
    public void Configure(EntityTypeBuilder<PoliticaCredito> builder)
    {
        builder.ToTable("PoliticasCredito", t =>
        {
            t.HasCheckConstraint("CK_PoliticasCredito_Umbral", "[UmbralAprobacion] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_PoliticasCredito_MaxEndeudamiento", "[PorcentajeMaxEndeudamiento] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_PoliticasCredito_MaxComprometible", "[PorcentajeMaxComprometible] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_PoliticasCredito_FactorDestinoRango", "[FactorDestinoMinimo] <= [FactorDestinoMaximo]");
        });
        builder.HasKey(p => p.Id);

        builder.Property(p => p.EsVigente).HasDefaultValue(false);
        builder.Property(p => p.UmbralAprobacion).HasColumnType("decimal(9,4)");
        builder.Property(p => p.MinimoBaseEvaluable).HasColumnType("decimal(9,2)");
        builder.Property(p => p.PorcentajeMaxEndeudamiento).HasColumnType("decimal(9,4)");
        builder.Property(p => p.PorcentajeMaxComprometible).HasColumnType("decimal(9,4)");
        builder.Property(p => p.FactorDestinoMaximo).HasColumnType("decimal(9,4)").HasDefaultValue(1.05m);
        builder.Property(p => p.FactorDestinoMinimo).HasColumnType("decimal(9,4)").HasDefaultValue(0.90m);
        builder.Property(p => p.FactorCapacidadBase).HasColumnType("decimal(9,4)").HasDefaultValue(1.00m);
        builder.Property(p => p.AjusteFactorAprecioGarantia).HasColumnType("decimal(9,4)").HasDefaultValue(0.05m);
        builder.Property(p => p.AjusteFactorProductivo).HasColumnType("decimal(9,4)").HasDefaultValue(0.05m);
        builder.Property(p => p.AjusteFactorGastosRecurrentes).HasColumnType("decimal(9,4)").HasDefaultValue(-0.05m);
        builder.Property(p => p.AjusteFactorConsume).HasColumnType("decimal(9,4)").HasDefaultValue(-0.05m);
        builder.Property(p => p.AjusteFactorDiscrecional).HasColumnType("decimal(9,4)").HasDefaultValue(-0.03m);
        builder.Property(p => p.VigenciaBuroDias).HasDefaultValue(30);
        builder.Property(p => p.FechaVigenciaDesde).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.MotivoCambio).HasMaxLength(1000);

        builder.HasIndex(p => p.NumeroVersion).IsUnique();
        builder.HasIndex(p => p.FechaVigenciaDesde);
        // Sólo una política vigente a la vez: índice único filtrado.
        builder.HasIndex(p => p.EsVigente)
            .IsUnique()
            .HasFilter("[EsVigente] = 1")
            .HasDatabaseName("UQ_PoliticasCredito_EsVigente");

        builder
            .HasOne(p => p.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.PoliticasCredito());
    }
}
