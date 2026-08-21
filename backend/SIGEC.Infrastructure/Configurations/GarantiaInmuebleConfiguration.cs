using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class GarantiaInmuebleConfiguration : IEntityTypeConfiguration<GarantiaInmueble>
{
    public void Configure(EntityTypeBuilder<GarantiaInmueble> builder)
    {
        builder.ToTable("GarantiasInmueble");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.NumeroSolar).HasMaxLength(30);
        builder.Property(i => i.NumeroManzana).HasMaxLength(30);
        builder.Property(i => i.Porcion).HasMaxLength(30);
        builder.Property(i => i.NumeroLibro).HasMaxLength(30);
        builder.Property(i => i.NumeroFolio).HasMaxLength(30);
        builder.Property(i => i.PropiedadesVivienda).HasMaxLength(100);
        builder.Property(i => i.EstadoVivienda).HasMaxLength(100);
        builder.Property(i => i.Parcela).HasMaxLength(30);
        builder.Property(i => i.DistritoCatastral).HasMaxLength(30);
        builder.Property(i => i.Limites).HasMaxLength(500);
        builder.Property(i => i.Extension).HasColumnType("decimal(18,2)");
        builder.Property(i => i.ValorTerreno).HasColumnType("decimal(18,2)");
        builder.Property(i => i.AreaTerreno).HasColumnType("decimal(18,2)");
        builder.Property(i => i.ValorConstruccion).HasColumnType("decimal(18,2)");
        builder.Property(i => i.AreaConstruccion).HasColumnType("decimal(18,2)");

        builder.HasIndex(i => i.GarantiaId).IsUnique();

        builder
            .HasOne(i => i.Garantia)
            .WithOne(g => g.DatosInmueble)
            .HasForeignKey<GarantiaInmueble>(i => i.GarantiaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(i => i.Provincia)
            .WithMany()
            .HasForeignKey(i => i.ProvinciaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(i => i.Municipio)
            .WithMany()
            .HasForeignKey(i => i.MunicipioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
