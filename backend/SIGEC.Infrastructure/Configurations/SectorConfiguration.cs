using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class SectorConfiguration : IEntityTypeConfiguration<Sector>
{
    public void Configure(EntityTypeBuilder<Sector> builder)
    {
        builder.ToTable("Sectores");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Activo).HasDefaultValue(true);

        builder.HasIndex(s => s.Codigo).IsUnique();
        builder.HasIndex(s => s.MunicipioId);

        builder
            .HasOne(s => s.Municipio)
            .WithMany(m => m.Sectores)
            .HasForeignKey(s => s.MunicipioId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.HasData(SeedData.Sectores());
    }
}
