using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class CapacidadPagoConfiguration : IEntityTypeConfiguration<CapacidadPago>
{
    public void Configure(EntityTypeBuilder<CapacidadPago> builder)
    {
        builder.ToTable("CapacidadPago", t =>
        {
            // El corazón del cálculo: CuotaMaxima es el MIN de los dos topes
            // de capacidad. Se guardan ambos topes para poder auditar cuál mandó.
            t.HasCheckConstraint(
                "CK_CapacidadPago_CuotaMaxima",
                "[CuotaMaxima] = CASE WHEN [TopeRatio] <= [TopeResidual] THEN [TopeRatio] ELSE [TopeResidual] END");
            t.HasCheckConstraint(
                "CK_CapacidadPago_CabeEnCapacidad",
                "[CabeEnCapacidad] = CASE WHEN [CuotaSolicitada] <= [CuotaMaxima] THEN 1 ELSE 0 END");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.IngresoGrupo).HasColumnType("decimal(18,2)");
        builder.Property(c => c.GastosDeclarados).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CargaInterna).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CargaExterna).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.Reintegro).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CapacidadBase).HasColumnType("decimal(18,2)");
        builder.Property(c => c.FactorDestinoAplicado).HasColumnType("decimal(9,4)").HasDefaultValue(1.0000m);
        builder.Property(c => c.TopeRatio).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TopeResidual).HasColumnType("decimal(18,2)");
        builder.Property(c => c.CuotaMaxima).HasColumnType("decimal(18,2)");
        builder.Property(c => c.CuotaSolicitada).HasColumnType("decimal(18,2)");
        builder.Property(c => c.PorcentajeEndeudamiento).HasColumnType("decimal(9,4)");
        builder.Property(c => c.BeneficioConsolidacion).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.FechaCalculo).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.SolicitudId);
        builder.HasIndex(c => c.FechaCalculo);

        builder
            .HasOne(c => c.Solicitud)
            .WithMany()
            .HasForeignKey(c => c.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.CondicionCredito)
            .WithMany()
            .HasForeignKey(c => c.CondicionCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.PoliticaCredito)
            .WithMany()
            .HasForeignKey(c => c.PoliticaCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.DestinoCredito)
            .WithMany()
            .HasForeignKey(c => c.DestinoCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
