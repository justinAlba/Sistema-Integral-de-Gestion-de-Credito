using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class HistorialCambioConfiguration : IEntityTypeConfiguration<HistorialCambio>
{
    public void Configure(EntityTypeBuilder<HistorialCambio> builder)
    {
        builder.ToTable("HistorialCambios");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.EntidadTipo).HasMaxLength(50).IsRequired();
        builder.Property(h => h.Campo).HasMaxLength(100).IsRequired();
        builder.Property(h => h.ValorAnterior).HasMaxLength(500);
        builder.Property(h => h.ValorNuevo).HasMaxLength(500);
        builder.Property(h => h.Motivo).HasMaxLength(500);
        builder.Property(h => h.Fecha).HasDefaultValueSql("SYSUTCDATETIME()");

        // La consulta típica es "dame el historial de esta entidad puntual" — índice compuesto
        // en el orden en que se filtra, no dos índices sueltos.
        builder.HasIndex(h => new { h.EntidadTipo, h.EntidadId, h.Fecha });

        builder
            .HasOne(h => h.Usuario)
            .WithMany()
            .HasForeignKey(h => h.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
