using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;
using SIGEC.Infrastructure.Persistence.Seed;

namespace SIGEC.Infrastructure.Configurations;

public class ModeloScoringConfiguration : IEntityTypeConfiguration<ModeloScoring>
{
    public void Configure(EntityTypeBuilder<ModeloScoring> builder)
    {
        builder.ToTable("ModelosScoring", t =>
        {
            t.HasCheckConstraint("CK_ModelosScoring_Estado", "[Estado] BETWEEN 1 AND 3");
        });
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Estado).HasDefaultValue(Domain.Enums.EstadoModeloScoring.Borrador);
        builder.Property(m => m.EsVigente).HasDefaultValue(false);
        builder.Property(m => m.PuntajeMaximoTotal).HasColumnType("decimal(9,2)").HasDefaultValue(100);
        builder.Property(m => m.Notas).HasMaxLength(1000);
        builder.Property(m => m.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(m => m.NumeroVersion).IsUnique();
        // Sólo un modelo vigente a la vez: índice único filtrado, no CHECK
        // (no es expresable por fila).
        builder.HasIndex(m => m.EsVigente)
            .IsUnique()
            .HasFilter("[EsVigente] = 1")
            .HasDatabaseName("UQ_ModelosScoring_EsVigente");

        builder
            .HasOne(m => m.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(m => m.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(m => m.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(m => m.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.ModelosScoring());
    }
}
