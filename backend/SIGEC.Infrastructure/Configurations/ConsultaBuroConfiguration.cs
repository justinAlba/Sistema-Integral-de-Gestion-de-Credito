using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ConsultaBuroConfiguration : IEntityTypeConfiguration<ConsultaBuro>
{
    public void Configure(EntityTypeBuilder<ConsultaBuro> builder)
    {
        builder.ToTable("ConsultasBuro", t =>
        {
            // Escala DataCrédito 150–950, mayor = menor riesgo. No confundir con la
            // escala 0–100 del modelo interno.
            t.HasCheckConstraint("CK_ConsultasBuro_Score", "[Score] BETWEEN 150 AND 950");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Proveedor).HasMaxLength(30).IsRequired();
        builder.Property(c => c.FechaConsulta).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.TasaCambio).HasColumnType("decimal(9,4)").HasDefaultValue(1.0000m);
        builder.Property(c => c.RespuestaCruda).HasColumnType("nvarchar(max)");
        builder.Property(c => c.CantidadCuentas).HasDefaultValue(0);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.ClienteId);
        builder.HasIndex(c => c.SolicitudId);
        builder.HasIndex(c => c.Proveedor);
        builder.HasIndex(c => c.FechaConsulta);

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
            .HasOne(c => c.Consentimiento)
            .WithMany()
            .HasForeignKey(c => c.ConsentimientoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.MonedaLocal)
            .WithMany()
            .HasForeignKey(c => c.MonedaLocalId)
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
