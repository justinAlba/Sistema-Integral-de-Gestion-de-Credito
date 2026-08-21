using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ActividadEconomicaConfiguration : IEntityTypeConfiguration<ActividadEconomica>
{
    public void Configure(EntityTypeBuilder<ActividadEconomica> builder)
    {
        builder.ToTable("ActividadesEconomicas", t =>
        {
            t.HasCheckConstraint(
                "CK_ActividadesEconomicas_Montos",
                "[IngresoMensual] >= 0 AND [OtrosIngresos] >= 0 AND [Remesas] >= 0 AND " +
                "[GastosMensuales] >= 0 AND [Ahorros] >= 0 AND [CantidadDependientes] >= 0");
            t.HasCheckConstraint("CK_ActividadesEconomicas_TipoSituacionLaboral", "[TipoSituacionLaboral] BETWEEN 1 AND 5");
            t.HasCheckConstraint(
                "CK_ActividadesEconomicas_Patrimonio",
                "[ActivoEfectivo] >= 0 AND [ActivoMueble] >= 0 AND [ActivoInmueble] >= 0 AND " +
                "[PasivoObligatorio] >= 0 AND [PasivoHipotecario] >= 0 AND [PasivoOtro] >= 0 AND " +
                "[GastoVivienda] >= 0");
        });
        builder.HasKey(a => a.ClienteId);

        builder.Property(a => a.Ocupacion).HasMaxLength(150);
        builder.Property(a => a.NombreEmpleador).HasMaxLength(200);

        builder.Property(a => a.IngresoMensual).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.OtrosIngresos).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.Remesas).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.GastosMensuales).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.Ahorros).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.CantidadDependientes).HasDefaultValue(0);

        builder.Property(a => a.ActivoEfectivo).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.ActivoMueble).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.ActivoInmueble).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.PasivoObligatorio).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.PasivoHipotecario).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.PasivoOtro).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(a => a.GastoVivienda).HasColumnType("decimal(18,2)").HasDefaultValue(0);

        builder.Property(a => a.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder
            .HasOne(a => a.SituacionLaboral)
            .WithMany()
            .HasForeignKey(a => a.SituacionLaboralId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(a => a.TipoVivienda)
            .WithMany()
            .HasForeignKey(a => a.TipoViviendaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(a => a.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(a => a.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(a => a.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(a => a.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
