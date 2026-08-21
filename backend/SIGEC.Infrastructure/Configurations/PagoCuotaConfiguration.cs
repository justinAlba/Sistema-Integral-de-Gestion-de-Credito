using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class PagoCuotaConfiguration : IEntityTypeConfiguration<PagoCuota>
{
    public void Configure(EntityTypeBuilder<PagoCuota> builder)
    {
        builder.ToTable("PagosCuotas", t =>
        {
            t.HasCheckConstraint("CK_PagosCuotas_MontoAplicado", "[MontoAplicado] > 0");
        });
        builder.HasKey(pc => new { pc.PagoId, pc.CuotaId });

        builder.Property(pc => pc.MontoAplicado).HasColumnType("decimal(18,2)");

        builder
            .HasOne(pc => pc.Pago)
            .WithMany(p => p.PagosCuotas)
            .HasForeignKey(pc => pc.PagoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Sin cascada: Prestamos → Cuotas ya es una ruta de cascada, y
        // Prestamos → Pagos → PagosCuotas → Cuotas sería una segunda ruta al
        // mismo destino, que SQL Server prohíbe.
        builder
            .HasOne(pc => pc.Cuota)
            .WithMany(c => c.PagosCuotas)
            .HasForeignKey(pc => pc.CuotaId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
