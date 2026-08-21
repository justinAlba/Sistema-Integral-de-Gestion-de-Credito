using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class OrigenDatoConfiguration : IEntityTypeConfiguration<OrigenDato>
{
    public void Configure(EntityTypeBuilder<OrigenDato> builder)
    {
        builder.ToTable("OrigenesDato");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(o => o.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(o => o.Activo).HasDefaultValue(true);
        builder.Property(o => o.BloqueaEvaluacion).HasDefaultValue(false);
        builder.Property(o => o.Descripcion).HasMaxLength(300);

        builder.HasIndex(o => o.Codigo).IsUnique();

        builder.HasData(SeedData.OrigenesDato());
    }
}
