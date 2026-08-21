using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class SeguroConfiguration : IEntityTypeConfiguration<Seguro>
{
    public void Configure(EntityTypeBuilder<Seguro> builder)
    {
        builder.ToTable("Seguros", t =>
        {
            t.HasCheckConstraint("CK_Seguros_TipoSeguro", "[TipoSeguro] BETWEEN 1 AND 3");
        });
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Aseguradora).HasMaxLength(150);
        builder.Property(s => s.NumeroPoliza).HasMaxLength(50);
        builder.Property(s => s.PrimaMensual).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(s => s.SumaAsegurada).HasColumnType("decimal(18,2)");
        builder.Property(s => s.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(s => s.CondicionCreditoId).IsUnique();

        builder
            .HasOne(s => s.ConfiguracionCargoSeguro)
            .WithMany()
            .HasForeignKey(s => s.ConfiguracionCargoSeguroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(s => s.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(s => s.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
