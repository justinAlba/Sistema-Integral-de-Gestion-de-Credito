using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class DescuentoAutomaticoConfiguration : IEntityTypeConfiguration<DescuentoAutomatico>
{
    public void Configure(EntityTypeBuilder<DescuentoAutomatico> builder)
    {
        builder.ToTable("DescuentosAutomaticos", t =>
        {
            t.HasCheckConstraint("CK_DescuentosAutomaticos_Monto", "[Monto] > 0");
            t.HasCheckConstraint("CK_DescuentosAutomaticos_Origen", "[Origen] BETWEEN 1 AND 2");
            t.HasCheckConstraint(
                "CK_DescuentosAutomaticos_Fechas",
                "[FechaFin] IS NULL OR [FechaFin] >= [FechaInicio]");
        });
        builder.HasKey(d => d.Id);

        builder.Property(d => d.NombreEmpleadorOBanco).HasMaxLength(150);
        builder.Property(d => d.NumeroCuentaOReferencia).HasMaxLength(50);
        builder.Property(d => d.Monto).HasColumnType("decimal(18,2)");
        builder.Property(d => d.Activo).HasDefaultValue(true);
        builder.Property(d => d.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(d => d.PrestamoId);
        builder.HasIndex(d => d.Activo);

        builder
            .HasOne(d => d.Prestamo)
            .WithMany(p => p.DescuentosAutomaticos)
            .HasForeignKey(d => d.PrestamoId)
            .OnDelete(DeleteBehavior.Cascade);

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
