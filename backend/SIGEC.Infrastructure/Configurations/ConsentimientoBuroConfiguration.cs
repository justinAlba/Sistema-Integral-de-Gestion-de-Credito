using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ConsentimientoBuroConfiguration : IEntityTypeConfiguration<ConsentimientoBuro>
{
    public void Configure(EntityTypeBuilder<ConsentimientoBuro> builder)
    {
        builder.ToTable("ConsentimientosBuro", t =>
        {
            t.HasCheckConstraint("CK_ConsentimientosBuro_Medio", "[Medio] BETWEEN 1 AND 3");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Alcance).HasMaxLength(200);
        builder.Property(c => c.FechaOtorgamiento).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.Revocado).HasDefaultValue(false);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.ClienteId);
        builder.HasIndex(c => c.SolicitudId);
        builder.HasIndex(c => c.FechaOtorgamiento);
        builder.HasIndex(c => c.FechaVencimiento);

        builder
            .HasOne(c => c.Cliente)
            .WithMany()
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.Solicitud)
            .WithMany()
            .HasForeignKey(c => c.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.Documento)
            .WithMany()
            .HasForeignKey(c => c.DocumentoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
