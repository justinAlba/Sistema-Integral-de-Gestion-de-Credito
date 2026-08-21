using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class DeudaConsolidadaConfiguration : IEntityTypeConfiguration<DeudaConsolidada>
{
    public void Configure(EntityTypeBuilder<DeudaConsolidada> builder)
    {
        builder.ToTable("DeudasConsolidadas");
        builder.HasKey(d => new { d.CapacidadPagoId, d.CuentaBuroId });

        builder.Property(d => d.CuotaCancelada).HasColumnType("decimal(18,2)");
        builder.Property(d => d.BalanceCancelado).HasColumnType("decimal(18,2)");

        // No hay columnas de auditoría en esta tabla puente: es deliberado
        // (§ scope del lote), no un olvido.

        builder
            .HasOne(d => d.CapacidadPago)
            .WithMany(c => c.DeudasConsolidadas)
            .HasForeignKey(d => d.CapacidadPagoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(d => d.CuentaBuro)
            .WithMany()
            .HasForeignKey(d => d.CuentaBuroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.EvidenciaDocumento)
            .WithMany()
            .HasForeignKey(d => d.EvidenciaDocumentoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
