using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class GrupoIndicadorConfiguration : IEntityTypeConfiguration<GrupoIndicador>
{
    public void Configure(EntityTypeBuilder<GrupoIndicador> builder)
    {
        builder.ToTable("GruposIndicador", t =>
        {
            t.HasCheckConstraint("CK_GruposIndicador_Letra", "[Letra] IN ('A','B','C','D')");
            t.HasCheckConstraint("CK_GruposIndicador_PuntajeMaximo", "[PuntajeMaximo] > 0");
        });
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Letra).HasColumnType("char(1)").IsRequired();
        builder.Property(g => g.PuntajeMaximo).HasColumnType("decimal(9,2)");
        builder.Property(g => g.Descripcion).HasMaxLength(200);

        builder.HasIndex(g => g.ModeloScoringId);
        builder.HasIndex(g => new { g.ModeloScoringId, g.Letra }).IsUnique();

        builder
            .HasOne(g => g.ModeloScoring)
            .WithMany(m => m.GruposIndicador)
            .HasForeignKey(g => g.ModeloScoringId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(SeedData.GruposIndicador());
    }
}
