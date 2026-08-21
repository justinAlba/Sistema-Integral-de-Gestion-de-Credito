using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class CategoriaRiesgoClienteConfiguration : IEntityTypeConfiguration<CategoriaRiesgoCliente>
{
    public void Configure(EntityTypeBuilder<CategoriaRiesgoCliente> builder)
    {
        builder.ToTable("CategoriasRiesgoCliente");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Codigo).HasMaxLength(20).IsRequired();
        builder.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Activo).HasDefaultValue(true);
        builder.Property(c => c.Orden).HasDefaultValue(0);

        builder.HasIndex(c => c.Codigo).IsUnique();

        builder.HasData(SeedData.CategoriasRiesgoCliente());
    }
}
