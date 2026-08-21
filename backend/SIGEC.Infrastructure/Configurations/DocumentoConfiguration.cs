using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("Documentos", t =>
        {
            t.HasCheckConstraint(
                "CK_Documentos_AlMenosUnaReferencia",
                "[ClienteId] IS NOT NULL OR [SolicitudId] IS NOT NULL");
        });
        builder.HasKey(d => d.Id);

        builder.Property(d => d.NombreArchivo).HasMaxLength(250);
        builder.Property(d => d.RutaAlmacenamiento).HasMaxLength(500);
        builder.Property(d => d.Requerido).HasDefaultValue(true);
        builder.Property(d => d.Adjuntado).HasDefaultValue(false);
        builder.Property(d => d.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(d => d.ClienteId);
        builder.HasIndex(d => d.SolicitudId);
        builder.HasIndex(d => d.Adjuntado);

        builder
            .HasOne(d => d.Cliente)
            .WithMany()
            .HasForeignKey(d => d.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.TipoDocumento)
            .WithMany()
            .HasForeignKey(d => d.TipoDocumentoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(d => d.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(d => d.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(d => d.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
