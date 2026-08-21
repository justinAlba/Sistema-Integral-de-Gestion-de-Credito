using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class TramoScoringConfiguration : IEntityTypeConfiguration<TramoScoring>
{
    public void Configure(EntityTypeBuilder<TramoScoring> builder)
    {
        builder.ToTable("TramosScoring", t =>
        {
            t.HasCheckConstraint("CK_TramosScoring_Tipo", "[Tipo] BETWEEN 1 AND 2");
            t.HasCheckConstraint("CK_TramosScoring_Puntaje", "[Puntaje] >= 0");
            // Los tramos categóricos (Tipo = 2) no usan límites; en los de
            // rango, LimiteSuperior NULL = sin techo.
            t.HasCheckConstraint(
                "CK_TramosScoring_Rango",
                "[Tipo] = 2 OR [LimiteSuperior] IS NULL OR [LimiteInferior] < [LimiteSuperior]");
        });
        builder.HasKey(tr => tr.Id);

        // LimiteInferior/LimiteSuperior son nullable: los tramos categóricos no los usan.
        builder.Property(tr => tr.LimiteInferior).HasColumnType("decimal(18,4)");
        builder.Property(tr => tr.LimiteSuperior).HasColumnType("decimal(18,4)");
        builder.Property(tr => tr.ValorCategorico).HasMaxLength(100);
        builder.Property(tr => tr.Etiqueta).HasMaxLength(100).IsRequired();
        builder.Property(tr => tr.Puntaje).HasColumnType("decimal(9,2)");
        builder.Property(tr => tr.Orden).HasDefaultValue(0);

        builder.HasIndex(tr => tr.VariableScoringId);

        builder
            .HasOne(tr => tr.VariableScoring)
            .WithMany(v => v.Tramos)
            .HasForeignKey(tr => tr.VariableScoringId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(SeedData.TramosScoring());
    }
}
