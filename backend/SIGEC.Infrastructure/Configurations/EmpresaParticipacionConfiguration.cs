using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class EmpresaParticipacionConfiguration : IEntityTypeConfiguration<EmpresaParticipacion>
{
    public void Configure(EntityTypeBuilder<EmpresaParticipacion> builder)
    {
        builder.ToTable("EmpresasParticipacion", t =>
        {
            // El esquema original documentaba TipoRelacion 1-3 (Socio, Accionista,
            // Representante); el enum de dominio ya creado TipoRelacionEmpresa
            // agrega Propietario=1 y corre el resto, por lo que el rango válido
            // real es 1-4. Se ajusta el CHECK al enum, fuente de verdad del código.
            t.HasCheckConstraint("CK_EmpresasParticipacion_TipoRelacion", "[TipoRelacion] BETWEEN 1 AND 4");
        });
        builder.HasKey(e => e.Id);

        builder.Property(e => e.NombreEmpresa).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Rnc).HasMaxLength(20);
        builder.Property(e => e.PorcentajeParticipacion).HasColumnType("decimal(9,4)");

        builder.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(e => e.ClienteId);

        builder
            .HasOne(e => e.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(e => e.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(e => e.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(e => e.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
