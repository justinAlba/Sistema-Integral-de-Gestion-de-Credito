using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class SobrescrituraEvaluacionConfiguration : IEntityTypeConfiguration<SobrescrituraEvaluacion>
{
    public void Configure(EntityTypeBuilder<SobrescrituraEvaluacion> builder)
    {
        builder.ToTable("SobrescriturasEvaluacion", t =>
        {
            // Obligatorio: no puede quedar vacía ni ser sólo espacios.
            t.HasCheckConstraint("CK_Sobrescrituras_Justificacion", "LEN(LTRIM(RTRIM([Justificacion]))) > 0");
        });
        builder.HasKey(s => s.Id);

        builder.Property(s => s.PuntajeOriginal).HasColumnType("decimal(9,2)");
        builder.Property(s => s.PuntajeAsignado).HasColumnType("decimal(9,2)");
        builder.Property(s => s.Justificacion).HasMaxLength(500).IsRequired();
        builder.Property(s => s.FechaSobrescritura).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(s => s.DetalleEvaluacionId);
        builder.HasIndex(s => s.UsuarioId);
        builder.HasIndex(s => s.FechaSobrescritura);

        builder
            .HasOne(s => s.DetalleEvaluacion)
            .WithMany(d => d.Sobrescrituras)
            .HasForeignKey(s => s.DetalleEvaluacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(s => s.TramoOriginal)
            .WithMany()
            .HasForeignKey(s => s.TramoOriginalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.TramoAsignado)
            .WithMany()
            .HasForeignKey(s => s.TramoAsignadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.Usuario)
            .WithMany()
            .HasForeignKey(s => s.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
