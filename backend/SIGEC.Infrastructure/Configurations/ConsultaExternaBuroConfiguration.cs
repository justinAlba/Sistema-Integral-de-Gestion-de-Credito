using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ConsultaExternaBuroConfiguration : IEntityTypeConfiguration<ConsultaExternaBuro>
{
    public void Configure(EntityTypeBuilder<ConsultaExternaBuro> builder)
    {
        builder.ToTable("ConsultasExternasBuro", t =>
        {
            t.HasCheckConstraint("CK_ConsultasExternasBuro_Score", "[Score] BETWEEN 150 AND 950");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.NumeroCedula).HasMaxLength(15).IsRequired();
        builder.Property(c => c.Proveedor).HasMaxLength(30).IsRequired();
        builder.Property(c => c.RespuestaCruda).HasColumnType("nvarchar(max)");
        builder.Property(c => c.CantidadCuentas).HasDefaultValue(0);
        builder.Property(c => c.FechaConsulta).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        // La dedup de 30 días busca por cédula + fecha: este índice la resuelve directo.
        builder.HasIndex(c => new { c.NumeroCedula, c.FechaConsulta });
        builder.HasIndex(c => c.ClienteId);

        builder
            .HasOne(c => c.Cliente)
            .WithMany()
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioConsulta)
            .WithMany()
            .HasForeignKey(c => c.UsuarioConsultaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
