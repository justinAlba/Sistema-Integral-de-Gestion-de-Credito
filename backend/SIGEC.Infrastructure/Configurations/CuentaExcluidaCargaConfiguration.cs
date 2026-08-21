using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class CuentaExcluidaCargaConfiguration : IEntityTypeConfiguration<CuentaExcluidaCarga>
{
    public void Configure(EntityTypeBuilder<CuentaExcluidaCarga> builder)
    {
        builder.ToTable("CuentasExcluidasCarga");
        builder.HasKey(c => new { c.CapacidadPagoId, c.CuentaBuroId });

        builder.Property(c => c.CuotaExcluida).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Motivo).HasMaxLength(300).IsRequired();

        // Sin columnas de auditoría, igual criterio que DeudasConsolidadas: snapshot puntual.

        builder
            .HasOne(c => c.CapacidadPago)
            .WithMany(c => c.CuentasExcluidas)
            .HasForeignKey(c => c.CapacidadPagoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.CuentaBuro)
            .WithMany()
            .HasForeignKey(c => c.CuentaBuroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
