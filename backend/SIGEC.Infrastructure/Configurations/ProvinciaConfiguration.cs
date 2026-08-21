using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class ProvinciaConfiguration : IEntityTypeConfiguration<Provincia>
{
    public void Configure(EntityTypeBuilder<Provincia> builder)
    {
        builder.ToTable("Provincias");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Activo).HasDefaultValue(true);

        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.HasData(SeedData.Provincias());
    }
}
