using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoViviendaConfiguration : IEntityTypeConfiguration<TipoVivienda>
{
    public void Configure(EntityTypeBuilder<TipoVivienda> builder)
    {
        builder.ToTable("TiposVivienda");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(20).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.Orden).HasDefaultValue(0);

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposVivienda());
    }
}
