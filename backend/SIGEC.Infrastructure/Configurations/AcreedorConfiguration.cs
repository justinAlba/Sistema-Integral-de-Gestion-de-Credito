using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class AcreedorConfiguration : IEntityTypeConfiguration<Acreedor>
{
    public void Configure(EntityTypeBuilder<Acreedor> builder)
    {
        builder.ToTable("Acreedores");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(a => a.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Activo).HasDefaultValue(true);
        builder.Property(a => a.TipoInstitucion).HasMaxLength(40).IsRequired();
        builder.Property(a => a.EsInterno).HasDefaultValue(false);

        builder.HasIndex(a => a.Codigo).IsUnique();
        builder.HasIndex(a => a.TipoInstitucion);

        builder.HasData(SeedData.Acreedores());
    }
}
