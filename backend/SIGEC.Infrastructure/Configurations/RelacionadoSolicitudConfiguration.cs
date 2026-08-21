using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class RelacionadoSolicitudConfiguration : IEntityTypeConfiguration<RelacionadoSolicitud>
{
    public void Configure(EntityTypeBuilder<RelacionadoSolicitud> builder)
    {
        builder.ToTable("RelacionadosSolicitud");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.IngresoReconocido).HasColumnType("decimal(18,2)");
        builder.Property(r => r.JustificacionIngreso).HasMaxLength(300);
        builder.Property(r => r.EsTitular).HasDefaultValue(false);
        builder.Property(r => r.ComputaIngreso).HasDefaultValue(true);
        builder.Property(r => r.Orden).HasDefaultValue(0);
        builder.Property(r => r.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(r => r.SolicitudId);
        builder.HasIndex(r => r.ClienteId);
        builder.HasIndex(r => r.ComputaIngreso);

        // Un solo titular por solicitud.
        builder.HasIndex(r => r.SolicitudId)
            .IsUnique()
            .HasDatabaseName("UQ_RelacionadosSolicitud_Titular")
            .HasFilter("[EsTitular] = 1");

        builder
            .HasOne(r => r.Cliente)
            .WithMany()
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(r => r.TipoRelacionado)
            .WithMany()
            .HasForeignKey(r => r.TipoRelacionadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(r => r.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(r => r.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(r => r.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(r => r.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
