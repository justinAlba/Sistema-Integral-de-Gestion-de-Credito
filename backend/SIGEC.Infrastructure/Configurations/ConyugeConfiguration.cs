using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ConyugeConfiguration : IEntityTypeConfiguration<Conyuge>
{
    public void Configure(EntityTypeBuilder<Conyuge> builder)
    {
        builder.ToTable("Conyuges");
        builder.HasKey(c => c.ClienteId);

        builder.Property(c => c.Nombres).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Apellidos).HasMaxLength(150).IsRequired();
        builder.Property(c => c.NumeroDocumento).HasMaxLength(20);
        builder.Property(c => c.Telefono).HasMaxLength(20);
        builder.Property(c => c.Ocupacion).HasMaxLength(150);
        builder.Property(c => c.IngresoMensual).HasColumnType("decimal(18,2)");

        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.NumeroDocumento);

        builder
            .HasOne(c => c.Cliente)
            .WithOne(cl => cl.Conyuge)
            .HasForeignKey<Conyuge>(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.ConyugeCliente)
            .WithMany()
            .HasForeignKey(c => c.ConyugeClienteId)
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
