using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;

namespace SIGEC.Infrastructure.Configurations;

public class CondicionCreditoConfiguration : IEntityTypeConfiguration<CondicionCredito>
{
    public void Configure(EntityTypeBuilder<CondicionCredito> builder)
    {
        builder.ToTable("CondicionesCredito", t =>
        {
            t.HasCheckConstraint("CK_CondicionesCredito_Tipo", "[Tipo] BETWEEN 1 AND 4");
            t.HasCheckConstraint("CK_CondicionesCredito_Monto", "[Monto] > 0");
            t.HasCheckConstraint("CK_CondicionesCredito_Plazo", "[PlazoMeses] > 0");
            t.HasCheckConstraint("CK_CondicionesCredito_Tasa", "[TasaAnual] BETWEEN 0 AND 100");
            t.HasCheckConstraint("CK_CondicionesCredito_MetodoAmortizacion", "[MetodoAmortizacion] BETWEEN 1 AND 2");
            t.HasCheckConstraint("CK_CondicionesCredito_Periodicidad", "[Periodicidad] BETWEEN 1 AND 3");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Monto).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TasaAnual).HasColumnType("decimal(9,4)");
        builder.Property(c => c.TasaMoratoria).HasColumnType("decimal(9,4)").HasDefaultValue(0);
        builder.Property(c => c.MetodoAmortizacion).HasDefaultValue(MetodoAmortizacion.Frances);
        builder.Property(c => c.Periodicidad).HasDefaultValue(Periodicidad.Mensual);
        builder.Property(c => c.MontoInicial).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.IncluyeSeguro).HasDefaultValue(false);
        builder.Property(c => c.ComisionPorcentaje).HasColumnType("decimal(9,4)").HasDefaultValue(0);
        builder.Property(c => c.DiasGracia).HasDefaultValue(0);
        builder.Property(c => c.CuotaCalculada).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Flexibilizado).HasDefaultValue(false);
        builder.Property(c => c.EsLineaCredito).HasDefaultValue(false);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.SolicitudId);
        builder.HasIndex(c => c.Tipo);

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

        builder
            .HasOne(c => c.Seguro)
            .WithOne(s => s.CondicionCredito)
            .HasForeignKey<Seguro>(s => s.CondicionCreditoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.Amortizaciones)
            .WithOne(a => a.CondicionCredito)
            .HasForeignKey(a => a.CondicionCreditoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
