using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ValidacionGarantiaConfiguration : IEntityTypeConfiguration<ValidacionGarantia>
{
    public void Configure(EntityTypeBuilder<ValidacionGarantia> builder)
    {
        builder.ToTable("ValidacionesGarantia", t =>
        {
            // Aprobada es la conjunción de las cuatro validaciones puntuales.
            t.HasCheckConstraint(
                "CK_ValidacionesGarantia_Aprobada",
                "[Aprobada] = CASE WHEN [Existe] = 1 AND [TasacionVigente] = 1 AND [CubreMonto] = 1 AND [DocumentacionCompleta] = 1 THEN 1 ELSE 0 END");
        });
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Existe).HasDefaultValue(false);
        builder.Property(v => v.TasacionVigente).HasDefaultValue(false);
        builder.Property(v => v.CubreMonto).HasDefaultValue(false);
        builder.Property(v => v.DocumentacionCompleta).HasDefaultValue(false);
        builder.Property(v => v.Aprobada).HasDefaultValue(false);
        builder.Property(v => v.Observaciones).HasMaxLength(500);
        builder.Property(v => v.FechaValidacion).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(v => v.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(v => v.SolicitudId);
        builder.HasIndex(v => v.Aprobada);

        builder
            .HasOne(v => v.Solicitud)
            .WithMany()
            .HasForeignKey(v => v.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(v => v.Garantia)
            .WithMany()
            .HasForeignKey(v => v.GarantiaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(v => v.UsuarioValidacion)
            .WithMany()
            .HasForeignKey(v => v.UsuarioValidacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(v => v.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(v => v.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(v => v.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(v => v.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
