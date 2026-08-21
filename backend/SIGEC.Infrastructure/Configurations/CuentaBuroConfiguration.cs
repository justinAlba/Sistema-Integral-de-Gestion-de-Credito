using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class CuentaBuroConfiguration : IEntityTypeConfiguration<CuentaBuro>
{
    public void Configure(EntityTypeBuilder<CuentaBuro> builder)
    {
        builder.ToTable("CuentasBuro", t =>
        {
            t.HasCheckConstraint("CK_CuentasBuro_TipoProducto", "[TipoProducto] BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_CuentasBuro_Estatus", "[Estatus] BETWEEN 1 AND 6");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.NumeroCuenta).HasMaxLength(50);
        builder.Property(c => c.LimiteCredito).HasColumnType("decimal(18,2)");
        builder.Property(c => c.BalanceActual).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.BalanceEnMora).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.CuotaMinima).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.MontoMaximoAprobado).HasColumnType("decimal(18,2)");
        builder.Property(c => c.EstaSaldada).HasDefaultValue(false);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.ConsultaBuroId);
        builder.HasIndex(c => c.AcreedorId);
        builder.HasIndex(c => c.TipoProducto);
        builder.HasIndex(c => c.FechaApertura);
        builder.HasIndex(c => c.Estatus);

        builder
            .HasOne(c => c.ConsultaBuro)
            .WithMany(cb => cb.Cuentas)
            .HasForeignKey(c => c.ConsultaBuroId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.Acreedor)
            .WithMany()
            .HasForeignKey(c => c.AcreedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.Moneda)
            .WithMany()
            .HasForeignKey(c => c.MonedaId)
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
