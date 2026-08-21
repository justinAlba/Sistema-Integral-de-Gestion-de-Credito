using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class EmpresaProveedoraConfiguration : IEntityTypeConfiguration<EmpresaProveedora>
{
    public void Configure(EntityTypeBuilder<EmpresaProveedora> builder)
    {
        builder.ToTable("EmpresasProveedoras", t =>
        {
            t.HasCheckConstraint("CK_EmpresasProveedoras_TipoEmpresa", "[TipoEmpresa] BETWEEN 1 AND 3");
        });
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Rnc).HasMaxLength(20);
        builder.Property(e => e.Activo).HasDefaultValue(true);
        builder.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(e => e.Nombre).IsUnique();

        builder.HasData(SeedData.EmpresasProveedoras());
    }
}
