using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class GarantiaVehiculoConfiguration : IEntityTypeConfiguration<GarantiaVehiculo>
{
    public void Configure(EntityTypeBuilder<GarantiaVehiculo> builder)
    {
        builder.ToTable("GarantiasVehiculo");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Tipo).HasMaxLength(50);
        builder.Property(v => v.Marca).HasMaxLength(50);
        builder.Property(v => v.Modelo).HasMaxLength(50);
        builder.Property(v => v.Color).HasMaxLength(30);
        builder.Property(v => v.Chasis).HasMaxLength(50);
        builder.Property(v => v.NumeroMotor).HasMaxLength(50);
        builder.Property(v => v.NumeroSerie).HasMaxLength(50);
        builder.Property(v => v.Placa).HasMaxLength(20);
        builder.Property(v => v.DuenoMatricula).HasMaxLength(150);
        builder.Property(v => v.CedulaDuenoMatricula).HasMaxLength(20);
        builder.Property(v => v.NombreVendedor).HasMaxLength(150);
        builder.Property(v => v.DireccionVendedor).HasMaxLength(200);
        builder.Property(v => v.CedulaVendedor).HasMaxLength(20);
        builder.Property(v => v.FinanciadoPor).HasMaxLength(100);
        builder.Property(v => v.TelefonoVendedor).HasMaxLength(20);
        builder.Property(v => v.ValorOrganismoRecaudador).HasColumnType("decimal(18,2)");
        builder.Property(v => v.ValorVenta).HasColumnType("decimal(18,2)");

        builder.HasIndex(v => v.GarantiaId).IsUnique();
        builder.HasIndex(v => v.Placa);
        builder.HasIndex(v => v.Chasis);

        builder
            .HasOne(v => v.Garantia)
            .WithOne(g => g.DatosVehiculo)
            .HasForeignKey<GarantiaVehiculo>(v => v.GarantiaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
