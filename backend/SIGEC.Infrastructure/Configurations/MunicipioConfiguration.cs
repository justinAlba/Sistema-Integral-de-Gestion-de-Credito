using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class MunicipioConfiguration : IEntityTypeConfiguration<Municipio>
{
    public void Configure(EntityTypeBuilder<Municipio> builder)
    {
        builder.ToTable("Municipios");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(m => m.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Activo).HasDefaultValue(true);

        builder.HasIndex(m => m.Codigo).IsUnique();
        builder.HasIndex(m => m.ProvinciaId);

        builder
            .HasOne(m => m.Provincia)
            .WithMany(p => p.Municipios)
            .HasForeignKey(m => m.ProvinciaId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.HasData(SeedData.Municipios());
    }
}
