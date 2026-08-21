using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.ToTable("Pagos", t =>
        {
            t.HasCheckConstraint("CK_Pagos_Monto", "[Monto] > 0");
            t.HasCheckConstraint("CK_Pagos_MetodoPago", "[MetodoPago] BETWEEN 1 AND 5");
        });
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Fecha).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.Monto).HasColumnType("decimal(18,2)");
        builder.Property(p => p.Referencia).HasMaxLength(80);

        builder.HasIndex(p => p.PrestamoId);
        builder.HasIndex(p => p.Fecha);

        builder
            .HasOne(p => p.Prestamo)
            .WithMany(pr => pr.Pagos)
            .HasForeignKey(p => p.PrestamoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(p => p.UsuarioRegistro)
            .WithMany()
            .HasForeignKey(p => p.UsuarioRegistroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
