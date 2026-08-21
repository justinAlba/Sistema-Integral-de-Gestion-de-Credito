using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class NotaPrestamoConfiguration : IEntityTypeConfiguration<NotaPrestamo>
{
    public void Configure(EntityTypeBuilder<NotaPrestamo> builder)
    {
        builder.ToTable("NotasPrestamo", t =>
        {
            t.HasCheckConstraint("CK_NotasPrestamo_Tipo", "[Tipo] BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_NotasPrestamo_Monto", "[Monto] > 0");
        });
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Fecha).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(n => n.Monto).HasColumnType("decimal(18,2)");
        builder.Property(n => n.Concepto).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Referencia).HasMaxLength(80);

        builder.HasIndex(n => n.PrestamoId);
        builder.HasIndex(n => n.Fecha);

        builder
            .HasOne(n => n.Prestamo)
            .WithMany(p => p.NotasPrestamo)
            .HasForeignKey(n => n.PrestamoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(n => n.UsuarioAutoriza)
            .WithMany()
            .HasForeignKey(n => n.UsuarioAutorizaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
