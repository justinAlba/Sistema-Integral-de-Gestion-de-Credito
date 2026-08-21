using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TipoDocumentoConfiguration : IEntityTypeConfiguration<TipoDocumento>
{
    public void Configure(EntityTypeBuilder<TipoDocumento> builder)
    {
        builder.ToTable("TiposDocumento");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Activo).HasDefaultValue(true);
        builder.Property(t => t.AplicaACliente).HasDefaultValue(false);
        builder.Property(t => t.AplicaASolicitud).HasDefaultValue(false);
        builder.Property(t => t.ObligatorioPorDefecto).HasDefaultValue(true);

        builder.HasIndex(t => t.Codigo).IsUnique();

        builder.HasData(SeedData.TiposDocumento());
    }
}
