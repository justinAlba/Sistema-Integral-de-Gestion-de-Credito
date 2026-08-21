using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class CargoConfiguration : IEntityTypeConfiguration<Cargo>
{
    public void Configure(EntityTypeBuilder<Cargo> builder)
    {
        builder.ToTable("Cargos");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(c => c.MontoMensual).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(c => c.Porcentaje).HasColumnType("decimal(9,4)");
        builder.Property(c => c.EsExterno).HasDefaultValue(false);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.CondicionCreditoId);

        builder
            .HasOne(c => c.CondicionCredito)
            .WithMany(cc => cc.Cargos)
            .HasForeignKey(c => c.CondicionCreditoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.ConfiguracionCargoSeguro)
            .WithMany()
            .HasForeignKey(c => c.ConfiguracionCargoSeguroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
