using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class EvaluacionConfiguration : IEntityTypeConfiguration<Evaluacion>
{
    public void Configure(EntityTypeBuilder<Evaluacion> builder)
    {
        builder.ToTable("Evaluaciones", t =>
        {
            t.HasCheckConstraint("CK_Evaluaciones_Estado", "[Estado] BETWEEN 1 AND 3");
            // El umbral y las bandas se leen sobre el porcentaje (obtenido /
            // máximo aplicable), no sobre el puntaje absoluto.
            t.HasCheckConstraint("CK_Evaluaciones_Porcentaje", "[Porcentaje] BETWEEN 0 AND 100");
        });
        builder.HasKey(e => e.Id);

        builder.Property(e => e.NumeroEvaluacion).HasMaxLength(20).IsRequired();
        builder.Property(e => e.Estado).HasDefaultValue(Domain.Enums.EstadoEvaluacion.SinEvaluar);
        builder.Property(e => e.PuntajeObtenido).HasColumnType("decimal(9,2)").HasDefaultValue(0);
        builder.Property(e => e.MaximoAplicable).HasColumnType("decimal(9,2)").HasDefaultValue(0);
        builder.Property(e => e.Porcentaje).HasColumnType("decimal(9,4)").HasDefaultValue(0);
        builder.Property(e => e.VariablesResueltas).HasDefaultValue(0);
        builder.Property(e => e.VariablesAplicables).HasDefaultValue(0);
        builder.Property(e => e.Aprobado).HasDefaultValue(false);
        builder.Property(e => e.PermiteAprobacionAutomatica).HasDefaultValue(false);
        builder.Property(e => e.FechaApertura).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(e => e.Observaciones).HasMaxLength(1000);
        builder.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(e => e.NumeroEvaluacion).IsUnique();
        builder.HasIndex(e => e.SolicitudId);
        builder.HasIndex(e => e.ConsultaBuroId);
        builder.HasIndex(e => e.AnalistaId);
        builder.HasIndex(e => e.Estado);
        builder.HasIndex(e => e.Porcentaje);
        builder.HasIndex(e => e.FechaApertura);

        builder
            .HasOne(e => e.Solicitud)
            .WithMany()
            .HasForeignKey(e => e.SolicitudId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(e => e.ModeloScoring)
            .WithMany()
            .HasForeignKey(e => e.ModeloScoringId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.PoliticaCredito)
            .WithMany()
            .HasForeignKey(e => e.PoliticaCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.CapacidadPago)
            .WithMany()
            .HasForeignKey(e => e.CapacidadPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.ConsultaBuro)
            .WithMany()
            .HasForeignKey(e => e.ConsultaBuroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.BandaRiesgo)
            .WithMany()
            .HasForeignKey(e => e.BandaRiesgoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.Analista)
            .WithMany()
            .HasForeignKey(e => e.AnalistaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(e => e.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(e => e.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
