using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEC.Domain.Entities;

namespace SIGEC.Infrastructure.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.TipoPersona).HasDefaultValue(Domain.Enums.TipoPersona.Fisica);
        builder.Property(c => c.NumeroDocumento).HasMaxLength(20).IsRequired();
        builder.Property(c => c.Nombres).HasMaxLength(150).IsRequired();
        // Sigue NOT NULL en la base (el tipo C# no es nullable) — persona jurídica, que no
        // tiene apellidos, simplemente guarda string.Empty aquí; sólo el contrato de la API
        // (CrearClienteRequest.Apellidos) lo vuelve opcional para no exigirlo en ese caso.
        builder.Property(c => c.Apellidos).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Nacionalidad).HasMaxLength(80).IsRequired();

        builder.Property(c => c.Telefono).HasMaxLength(20).IsRequired();
        builder.Property(c => c.TelefonoAlterno).HasMaxLength(20);
        builder.Property(c => c.Email).HasMaxLength(150);

        builder.Property(c => c.Direccion).HasMaxLength(250).IsRequired();

        builder.Property(c => c.FechaCreacion).HasDefaultValueSql("SYSUTCDATETIME()");
        builder.Property(c => c.FechaRegistro).HasDefaultValueSql("SYSUTCDATETIME()");

        // Cumplimiento KYC/AML.
        builder.Property(c => c.Rnc).HasMaxLength(15);
        builder.Property(c => c.EsPep).HasDefaultValue(false);
        builder.Property(c => c.AdministraFondosPublicos).HasDefaultValue(false);
        builder.Property(c => c.EsGubernamental).HasDefaultValue(false);
        builder.Property(c => c.LimiteCredito).HasColumnType("decimal(18,2)");
        builder.Property(c => c.EnListaSospechosos).HasDefaultValue(false);
        builder.Property(c => c.NotaSospechoso).HasMaxLength(500);

        // Rangos de los enums de dominio. El tipo C# ya los limita en memoria,
        // pero sin esto la base acepta cualquier INT insertado fuera de la app
        // (carga masiva, script suelto, etc.) — ver database/01_Esquema.sql.
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Clientes_TipoPersona", "[TipoPersona] BETWEEN 1 AND 2");
            t.HasCheckConstraint("CK_Clientes_TipoDocumento", "[TipoDocumento] BETWEEN 1 AND 3");
            // Consistencia TipoPersona↔TipoDocumento a nivel de base, defensa en profundidad
            // detrás de ValidadorTipoPersona (que ya bloquea esto antes del INSERT/UPDATE con un
            // 400 claro) — física con cédula/pasaporte, jurídica sólo con RNC.
            t.HasCheckConstraint(
                "CK_Clientes_TipoPersona_TipoDocumento",
                "([TipoPersona] = 1 AND [TipoDocumento] IN (1, 2)) OR ([TipoPersona] = 2 AND [TipoDocumento] = 3)");
            t.HasCheckConstraint("CK_Clientes_Sexo", "[Sexo] IS NULL OR [Sexo] BETWEEN 1 AND 2");
            t.HasCheckConstraint("CK_Clientes_EstadoCivil", "[EstadoCivil] IS NULL OR [EstadoCivil] BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Clientes_Estado", "[Estado] BETWEEN 1 AND 3");
            t.HasCheckConstraint("CK_Clientes_TipoPep", "[TipoPep] IS NULL OR [TipoPep] BETWEEN 1 AND 4");
            t.HasCheckConstraint("CK_Clientes_LimiteCredito", "[LimiteCredito] IS NULL OR [LimiteCredito] >= 0");
        });

        // Un mismo número de documento no puede repetirse entre clientes.
        builder.HasIndex(c => c.NumeroDocumento).IsUnique();
        builder.HasIndex(c => c.Nombres);
        builder.HasIndex(c => c.Apellidos);
        builder.HasIndex(c => c.SectorId);
        builder.HasIndex(c => c.Estado);
        builder.HasIndex(c => c.FechaRegistro);
        builder.HasIndex(c => c.Rnc);
        builder.HasIndex(c => c.EsPep);
        builder.HasIndex(c => c.EnListaSospechosos);

        builder
            .HasOne(c => c.Sector)
            .WithMany()
            .HasForeignKey(c => c.SectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.CategoriaRiesgo)
            .WithMany()
            .HasForeignKey(c => c.CategoriaRiesgoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioMarcadoSospechoso)
            .WithMany()
            .HasForeignKey(c => c.UsuarioMarcadoSospechosoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioCreacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioCreacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.UsuarioModificacion)
            .WithMany()
            .HasForeignKey(c => c.UsuarioModificacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(c => c.Conyuge)
            .WithOne(cy => cy.Cliente)
            .HasForeignKey<Conyuge>(cy => cy.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(c => c.ActividadEconomica)
            .WithOne(a => a.Cliente)
            .HasForeignKey<ActividadEconomica>(a => a.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.EmpresasParticipacion)
            .WithOne(e => e.Cliente)
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
