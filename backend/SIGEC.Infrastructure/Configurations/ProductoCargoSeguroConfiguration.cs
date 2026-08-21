using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ProductoCargoSeguroConfiguration : IEntityTypeConfiguration<ProductoCargoSeguro>
{
    public void Configure(EntityTypeBuilder<ProductoCargoSeguro> builder)
    {
        builder.ToTable("ProductosCargoSeguro");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Obligatorio).HasDefaultValue(false);
        builder.Property(p => p.Activo).HasDefaultValue(true);

        builder.HasIndex(p => new { p.TipoProductoId, p.ConfiguracionCargoSeguroId }).IsUnique();

        builder
            .HasOne(p => p.TipoProducto)
            .WithMany(t => t.CargosSeguros)
            .HasForeignKey(p => p.TipoProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(p => p.ConfiguracionCargoSeguro)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.ConfiguracionCargoSeguroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
