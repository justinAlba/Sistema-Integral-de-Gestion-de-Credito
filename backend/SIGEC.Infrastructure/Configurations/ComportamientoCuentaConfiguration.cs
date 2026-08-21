using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ComportamientoCuentaConfiguration : IEntityTypeConfiguration<ComportamientoCuenta>
{
    public void Configure(EntityTypeBuilder<ComportamientoCuenta> builder)
    {
        builder.ToTable("ComportamientoCuenta", t =>
        {
            t.HasCheckConstraint("CK_ComportamientoCuenta_Codigo", "[Codigo] IS NULL OR [Codigo] BETWEEN 0 AND 7");
        });
        builder.HasKey(c => new { c.CuentaBuroId, c.AnioMes });

        builder
            .HasOne(c => c.CuentaBuro)
            .WithMany(cb => cb.Comportamientos)
            .HasForeignKey(c => c.CuentaBuroId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
