using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class PrestamoConfiguration : IEntityTypeConfiguration<Prestamo>
{
    public void Configure(EntityTypeBuilder<Prestamo> builder)
    {
        builder.ToTable("Prestamos", t =>
        {
            t.HasCheckConstraint("CK_Prestamos_MetodoDesembolso", "[MetodoDesembolso] BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_Prestamos_Estado", "[Estado] BETWEEN 1 AND 4");
        });
        builder.HasKey(p => p.Id);

        builder.Property(p => p.NumeroPrestamo).HasMaxLength(20).IsRequired();
        builder.Property(p => p.MontoDesembolsado).HasColumnType("decimal(18,2)");
        builder.Property(p => p.MontoNetoDesembolsado).HasColumnType("decimal(18,2)");
        builder.Property(p => p.FechaDesembolso).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(p => p.CuentaDestino).HasMaxLength(50);
        builder.Property(p => p.Referencia).HasMaxLength(50);
        builder.Property(p => p.SaldoCapital).HasColumnType("decimal(18,2)");
        builder.Property(p => p.DiasMoraActual).HasDefaultValue(0);
        builder.Property(p => p.Estado).HasDefaultValue(Domain.Enums.EstadoPrestamo.Vigente);
        builder.Property(p => p.EsReenganchado).HasDefaultValue(false);
        builder.Property(p => p.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(p => p.NumeroPrestamo).IsUnique();
        builder.HasIndex(p => p.SolicitudId).IsUnique();
        builder.HasIndex(p => p.ClienteId);
        builder.HasIndex(p => p.FechaDesembolso);
        builder.HasIndex(p => p.SaldoCapital);
        builder.HasIndex(p => p.DiasMoraActual);
        builder.HasIndex(p => p.Estado);

        builder
            .HasOne(p => p.Solicitud)
            .WithMany()
            .HasForeignKey(p => p.SolicitudId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.CondicionCredito)
            .WithMany()
            .HasForeignKey(p => p.CondicionCreditoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.PrestamoAnterior)
            .WithMany()
            .HasForeignKey(p => p.PrestamoAnteriorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioDesembolso)
            .WithMany()
            .HasForeignKey(p => p.UsuarioDesembolsoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(p => p.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(p => p.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
