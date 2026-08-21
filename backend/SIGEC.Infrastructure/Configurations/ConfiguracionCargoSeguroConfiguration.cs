using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class ConfiguracionCargoSeguroConfiguration : IEntityTypeConfiguration<ConfiguracionCargoSeguro>
{
    public void Configure(EntityTypeBuilder<ConfiguracionCargoSeguro> builder)
    {
        builder.ToTable("ConfiguracionesCargoSeguro", t =>
        {
            t.HasCheckConstraint("CK_ConfiguracionesCargoSeguro_Porcentaje", "[Porcentaje] >= 0 AND [Porcentaje] <= 100");
        });
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Porcentaje).HasColumnType("decimal(9,4)");
        builder.Property(c => c.Activo).HasDefaultValue(true);
        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => new { c.TipoCargoSeguroId, c.EmpresaProveedoraId }).IsUnique();

        builder
            .HasOne(c => c.TipoCargoSeguro)
            .WithMany(t => t.Configuraciones)
            .HasForeignKey(c => c.TipoCargoSeguroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.EmpresaProveedora)
            .WithMany(e => e.Configuraciones)
            .HasForeignKey(c => c.EmpresaProveedoraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.ConfiguracionesCargoSeguro());
    }
}
