using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class RequisitoDestinoConfiguration : IEntityTypeConfiguration<RequisitoDestino>
{
    public void Configure(EntityTypeBuilder<RequisitoDestino> builder)
    {
        builder.ToTable("RequisitosDestino");
        builder.HasKey(r => new { r.DestinoCreditoId, r.TipoDocumentoId });

        builder.Property(r => r.Obligatorio).HasDefaultValue(true);
        builder.Property(r => r.MontoDesde).HasColumnType("decimal(18,2)");

        builder
            .HasOne(r => r.DestinoCredito)
            .WithMany(d => d.RequisitosDestino)
            .HasForeignKey(r => r.DestinoCreditoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(r => r.TipoDocumento)
            .WithMany(t => t.RequisitosDestino)
            .HasForeignKey(r => r.TipoDocumentoId)
            .OnDelete(DeleteBehavior.ClientSetNull);
    }
}
