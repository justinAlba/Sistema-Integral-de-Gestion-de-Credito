using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class CuotaConfiguration : IEntityTypeConfiguration<Cuota>
{
    public void Configure(EntityTypeBuilder<Cuota> builder)
    {
        builder.ToTable("Cuotas", t =>
        {
            t.HasCheckConstraint("CK_Cuotas_Estado", "[Estado] BETWEEN 1 AND 4");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Capital).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Interes).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Seguro).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CargoTotal).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.Mora).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CuotaTotal).HasColumnType("decimal(18,2)");
        builder.Property(c => c.MontoPagado).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.SaldoPendiente).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Estado).HasDefaultValue(Domain.Enums.EstadoCuota.Pendiente);

        builder.HasIndex(c => new { c.PrestamoId, c.Numero }).IsUnique();
        builder.HasIndex(c => c.PrestamoId);
        builder.HasIndex(c => c.FechaVencimiento);
        builder.HasIndex(c => c.Estado);

        builder
            .HasOne(c => c.Prestamo)
            .WithMany(p => p.Cuotas)
            .HasForeignKey(c => c.PrestamoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
