using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class PropuestaCreditoConfiguration : IEntityTypeConfiguration<PropuestaCredito>
{
    public void Configure(EntityTypeBuilder<PropuestaCredito> builder)
    {
        builder.ToTable("PropuestasCredito", t =>
        {
            t.HasCheckConstraint("CK_PropuestasCredito_RespuestaAnalista", "[RespuestaAnalista] BETWEEN 0 AND 3");
        });
        builder.HasKey(p => p.Id);

        // 200 se quedaba corto: el texto real incluye los tres términos del cálculo con sus
        // cifras (bug encontrado en producción — SqlException de truncamiento, no detectado
        // en la verificación de Fase 8 porque ese escenario daba un texto más corto).
        builder.Property(p => p.MotivoRecomendacion).HasMaxLength(1000);
        builder.Property(p => p.RespuestaAnalista).HasDefaultValue(Domain.Enums.RespuestaAnalista.Pendiente);
        builder.Property(p => p.FechaPropuesta).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(p => p.SolicitudId);
        builder.HasIndex(p => p.FechaPropuesta);

        builder
            .HasOne(p => p.Solicitud)
            .WithMany()
            .HasForeignKey(p => p.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.Evaluacion)
            .WithMany()
            .HasForeignKey(p => p.EvaluacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.CondicionSolicitada)
            .WithMany()
            .HasForeignKey(p => p.CondicionSolicitadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.CondicionRecomendada)
            .WithMany()
            .HasForeignKey(p => p.CondicionRecomendadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.CondicionAprobada)
            .WithMany()
            .HasForeignKey(p => p.CondicionAprobadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
