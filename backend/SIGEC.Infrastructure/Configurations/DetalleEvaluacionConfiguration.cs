using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class DetalleEvaluacionConfiguration : IEntityTypeConfiguration<DetalleEvaluacion>
{
    public void Configure(EntityTypeBuilder<DetalleEvaluacion> builder)
    {
        builder.ToTable("DetallesEvaluacion", t =>
        {
            t.HasCheckConstraint("CK_DetallesEvaluacion_Estado", "[EstadoResolucion] BETWEEN 1 AND 4");
            // NoAplica (3) no puntúa; su PuntajeObtenido debe quedar en 0.
            t.HasCheckConstraint(
                "CK_DetallesEvaluacion_NoAplicaSinPuntaje",
                "[EstadoResolucion] <> 3 OR [PuntajeObtenido] = 0");
        });
        builder.HasKey(d => d.Id);

        builder.Property(d => d.ValorCrudo).HasMaxLength(200);
        builder.Property(d => d.ValorFormateado).HasMaxLength(200);
        builder.Property(d => d.EtiquetaTramo).HasMaxLength(100);
        builder.Property(d => d.PuntajeObtenido).HasColumnType("decimal(9,2)").HasDefaultValue(0);
        builder.Property(d => d.PuntajeMaximo).HasColumnType("decimal(9,2)");
        builder.Property(d => d.MotivoNoAplica).HasMaxLength(200);
        builder.Property(d => d.JustificacionCalculo).HasMaxLength(300);
        builder.Property(d => d.FueSobrescrito).HasDefaultValue(false);
        builder.Property(d => d.EsManual).HasDefaultValue(false);

        builder.HasIndex(d => d.EvaluacionId);
        builder.HasIndex(d => d.VariableScoringId);
        builder.HasIndex(d => d.FueSobrescrito);
        builder.HasIndex(d => new { d.EvaluacionId, d.VariableScoringId }).IsUnique();

        builder
            .HasOne(d => d.Evaluacion)
            .WithMany(e => e.Detalles)
            .HasForeignKey(d => d.EvaluacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(d => d.VariableScoring)
            .WithMany()
            .HasForeignKey(d => d.VariableScoringId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.TramoScoring)
            .WithMany()
            .HasForeignKey(d => d.TramoScoringId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
