using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class RazonRechazoConfiguration : IEntityTypeConfiguration<RazonRechazo>
{
    public void Configure(EntityTypeBuilder<RazonRechazo> builder)
    {
        builder.ToTable("RazonesRechazo");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(r => r.Activo).HasDefaultValue(true);
        builder.Property(r => r.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(r => r.Nombre).IsUnique();

        builder.HasData(
            new RazonRechazo { Id = 1, Nombre = "Buró de crédito desfavorable", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 2, Nombre = "Capacidad de pago insuficiente", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 3, Nombre = "Documentación incompleta o inconsistente", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 4, Nombre = "No cumple política interna de crédito", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 5, Nombre = "Referencias no verificables", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 6, Nombre = "Desistimiento del socio", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new RazonRechazo { Id = 7, Nombre = "Otro", Activo = true, FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
