using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class AmortizacionConfiguration : IEntityTypeConfiguration<Amortizacion>
{
    public void Configure(EntityTypeBuilder<Amortizacion> builder)
    {
        builder.ToTable("Amortizaciones");
        builder.HasKey(a => new { a.CondicionCreditoId, a.Numero });

        builder.Property(a => a.Capital).HasColumnType("decimal(18,2)");
        builder.Property(a => a.Interes).HasColumnType("decimal(18,2)");
        builder.Property(a => a.Seguro).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.CuotaTotal).HasColumnType("decimal(18,2)");
        builder.Property(a => a.SaldoPendiente).HasColumnType("decimal(18,2)");
    }
}
