using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
        builder.Property(u => u.HashContrasena).HasMaxLength(200).IsRequired();
        builder.Property(u => u.Nombres).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Apellidos).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.Property(u => u.CodigoEmpleado).HasMaxLength(20).IsRequired();
        builder.Property(u => u.Activo).HasDefaultValue(true);
        builder.Property(u => u.IntentosFallidos).HasDefaultValue(0);
        builder.Property(u => u.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(u => u.NombreUsuario).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.CodigoEmpleado).IsUnique();
        builder.HasIndex(u => u.Activo);

        // Autorreferencia por las columnas de auditoría: sin cascada para
        // evitar el ciclo que EF Core rechaza (múltiples rutas de cascada
        // hacia la misma tabla).
        builder
            .HasOne(u => u.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(u => u.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasOne(u => u.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(u => u.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(SeedData.Usuarios());
    }
}
