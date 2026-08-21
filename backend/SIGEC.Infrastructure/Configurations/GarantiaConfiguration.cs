using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class GarantiaConfiguration : IEntityTypeConfiguration<Garantia>
{
    public void Configure(EntityTypeBuilder<Garantia> builder)
    {
        builder.ToTable("Garantias", t =>
        {
            t.HasCheckConstraint("CK_Garantias_ValorTasado", "[ValorTasado] > 0");
            t.HasCheckConstraint("CK_Garantias_Estado", "[Estado] BETWEEN 1 AND 3");
        });
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Descripcion).HasMaxLength(300).IsRequired();
        builder.Property(g => g.ValorTasado).HasColumnType("decimal(18,2)");
        builder.Property(g => g.UbicacionOMatricula).HasMaxLength(150);
        builder.Property(g => g.Estado).HasDefaultValue(Domain.Enums.EstadoGarantia.Activa);
        builder.Property(g => g.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(g => g.IdAlterno).HasMaxLength(50);
        builder.Property(g => g.DireccionPropiedad).HasMaxLength(300);
        builder.Property(g => g.NumeroRegistro).HasMaxLength(50);
        builder.Property(g => g.EsNueva).HasDefaultValue(false);
        builder.Property(g => g.Propietario).HasMaxLength(150);
        builder.Property(g => g.CarpetaImagenes).HasMaxLength(260);
        builder.Property(g => g.Notas).HasMaxLength(1000);

        builder.Property(g => g.Asegurada).HasDefaultValue(false);
        builder.Property(g => g.Aseguradora).HasMaxLength(150);
        builder.Property(g => g.NumeroPoliza).HasMaxLength(50);

        builder.HasIndex(g => g.SolicitudId);
        builder.HasIndex(g => g.FechaVencimientoTasacion);
        builder.HasIndex(g => g.Estado);
        builder.HasIndex(g => g.GaranteId);

        builder
            .HasOne(g => g.TipoGarantia)
            .WithMany()
            .HasForeignKey(g => g.TipoGarantiaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(g => g.GrupoGarantia)
            .WithMany()
            .HasForeignKey(g => g.GrupoGarantiaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(g => g.Garante)
            .WithMany()
            .HasForeignKey(g => g.GaranteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(g => g.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(g => g.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(g => g.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(g => g.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Cierra la dependencia circular con Prestamos, ahora que la tabla existe.
        builder
            .HasOne(g => g.Prestamo)
            .WithMany(p => p.Garantias)
            .HasForeignKey(g => g.PrestamoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
