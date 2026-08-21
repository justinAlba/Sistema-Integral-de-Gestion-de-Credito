using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class SolicitudConfiguration : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(EntityTypeBuilder<Solicitud> builder)
    {
        builder.ToTable("Solicitudes", t =>
        {
            t.HasCheckConstraint("CK_Solicitudes_Estado", "[Estado] BETWEEN 1 AND 7");
            t.HasCheckConstraint(
                "CK_Solicitudes_MotivoRechazo",
                "[Estado] <> 6 OR [MotivoRechazo] IS NOT NULL");
        });
        builder.HasKey(s => s.Id);

        builder.Property(s => s.NumeroSolicitud).HasMaxLength(20).IsRequired();
        builder.Property(s => s.NotasAdicionales).HasMaxLength(500);
        builder.Property(s => s.MotivoRechazo).HasMaxLength(500);

        builder.Property(s => s.Estado).HasDefaultValue(Domain.Enums.EstadoSolicitud.Temporal);
        builder.Property(s => s.FechaSolicitud).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(s => s.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(s => s.NumeroSolicitud).IsUnique();
        builder.HasIndex(s => s.ClienteId);
        builder.HasIndex(s => s.Estado);
        builder.HasIndex(s => s.FechaSolicitud);
        builder.HasIndex(s => s.AnalistaAsignadoId);

        builder
            .HasOne(s => s.Cliente)
            .WithMany()
            .HasForeignKey(s => s.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.TipoProducto)
            .WithMany()
            .HasForeignKey(s => s.TipoProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.DestinoCredito)
            .WithMany()
            .HasForeignKey(s => s.DestinoCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.RazonRechazo)
            .WithMany()
            .HasForeignKey(s => s.RazonRechazoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.ClasificacionPrestamo)
            .WithMany()
            .HasForeignKey(s => s.ClasificacionPrestamoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.AnalistaAsignado)
            .WithMany()
            .HasForeignKey(s => s.AnalistaAsignadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.UsuarioDecision)
            .WithMany()
            .HasForeignKey(s => s.UsuarioDecisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(s => s.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(s => s.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(s => s.CondicionesCredito)
            .WithOne(c => c.Solicitud)
            .HasForeignKey(c => c.SolicitudId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(s => s.Documentos)
            .WithOne(d => d.Solicitud)
            .HasForeignKey(d => d.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(s => s.Relacionados)
            .WithOne(r => r.Solicitud)
            .HasForeignKey(r => r.SolicitudId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(s => s.Garantias)
            .WithOne(g => g.Solicitud)
            .HasForeignKey(g => g.SolicitudId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
