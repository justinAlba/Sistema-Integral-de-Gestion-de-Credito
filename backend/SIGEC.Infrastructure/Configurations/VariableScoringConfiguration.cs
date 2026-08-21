using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class VariableScoringConfiguration : IEntityTypeConfiguration<VariableScoring>
{
    public void Configure(EntityTypeBuilder<VariableScoring> builder)
    {
        builder.ToTable("VariablesScoring", t =>
        {
            t.HasCheckConstraint("CK_VariablesScoring_PuntajeMaximo", "[PuntajeMaximo] > 0");
            t.HasCheckConstraint("CK_VariablesScoring_TipoResolucion", "[TipoResolucion] BETWEEN 1 AND 2");
            t.HasCheckConstraint("CK_VariablesScoring_TipoDato", "[TipoDato] BETWEEN 1 AND 2");
            // 1=Siempre,2=SiExigeGarantia,3=SiAdmiteInicial,4=SiHayHistorialInterno,
            // 5=SiBuroReportaCuentas — la decide el modelo, nunca el analista a mano.
            t.HasCheckConstraint("CK_VariablesScoring_ReglaAplicabilidad", "[ReglaAplicabilidad] BETWEEN 1 AND 5");
        });
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Codigo).HasMaxLength(50).IsRequired();
        builder.Property(v => v.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(v => v.Descripcion).HasMaxLength(300);
        builder.Property(v => v.PuntajeMaximo).HasColumnType("decimal(9,2)");
        builder.Property(v => v.UnidadNatural).HasMaxLength(30);
        builder.Property(v => v.ReglaAplicabilidad).HasDefaultValue(Domain.Enums.ReglaAplicabilidad.Siempre);
        builder.Property(v => v.PermiteSobrescritura).HasDefaultValue(false);
        builder.Property(v => v.Activa).HasDefaultValue(true);
        builder.Property(v => v.Orden).HasDefaultValue(0);

        builder.HasIndex(v => v.ModeloScoringId);
        builder.HasIndex(v => v.GrupoIndicadorId);
        builder.HasIndex(v => v.Activa);
        builder.HasIndex(v => new { v.ModeloScoringId, v.Codigo }).IsUnique();

        builder
            .HasOne(v => v.ModeloScoring)
            .WithMany(m => m.VariablesScoring)
            .HasForeignKey(v => v.ModeloScoringId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(v => v.GrupoIndicador)
            .WithMany(g => g.VariablesScoring)
            .HasForeignKey(v => v.GrupoIndicadorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(v => v.OrigenDato)
            .WithMany()
            .HasForeignKey(v => v.OrigenDatoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.VariablesScoring());
    }
}
