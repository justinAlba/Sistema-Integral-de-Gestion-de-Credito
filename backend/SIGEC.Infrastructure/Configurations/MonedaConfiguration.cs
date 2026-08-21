using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class MonedaConfiguration : IEntityTypeConfiguration<Moneda>
{
    public void Configure(EntityTypeBuilder<Moneda> builder)
    {
        builder.ToTable("Monedas");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(m => m.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Activo).HasDefaultValue(true);
        builder.Property(m => m.Simbolo).HasMaxLength(5).IsRequired();
        builder.Property(m => m.EsLocal).HasDefaultValue(false);

        builder.HasIndex(m => m.Codigo).IsUnique();

        // Índice único filtrado: sólo una moneda puede ser local.
        builder.HasIndex(m => m.EsLocal)
            .IsUnique()
            .HasFilter("[EsLocal] = 1");

        builder.HasData(SeedData.Monedas());
    }
}
