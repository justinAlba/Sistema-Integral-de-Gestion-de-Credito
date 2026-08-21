using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ValidacionCedulaConfiguration : IEntityTypeConfiguration<ValidacionCedula>
{
    public void Configure(EntityTypeBuilder<ValidacionCedula> builder)
    {
        builder.ToTable("ValidacionesCedula");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.NumeroCedula).HasMaxLength(20).IsRequired();
        builder.Property(v => v.Proveedor).HasMaxLength(20).IsRequired();
        builder.Property(v => v.RespuestaCruda).HasColumnType("nvarchar(max)");

        builder.Property(v => v.ConsultaJceRealizada).HasDefaultValue(false);
        builder.Property(v => v.FechaConsulta).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(v => v.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(v => v.ClienteId);
        builder.HasIndex(v => v.NumeroCedula);
        builder.HasIndex(v => v.FechaConsulta);

        builder
            .HasOne(v => v.Cliente)
            .WithMany()
            .HasForeignKey(v => v.ClienteId)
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
