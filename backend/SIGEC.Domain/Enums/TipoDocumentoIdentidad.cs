namespace SIGEC.Domain.Enums;

/// <summary>El documento con el que el cliente se identifica. <see cref="Rnc"/> sólo aplica a
/// <see cref="TipoPersona.Juridica"/> — una empresa no tiene cédula. Persona física usa
/// <see cref="Cedula"/> (o <see cref="Pasaporte"/> si es extranjera); si además tiene RNC propio
/// como comerciante, eso vive en <see cref="Entities.Cliente.Rnc"/>, un campo aparte — no es su
/// tipo de documento. Ver docs/PLAN-Persona-Fisica-Juridica.md.</summary>
public enum TipoDocumentoIdentidad
{
    Cedula = 1,
    Pasaporte = 2,
    Rnc = 3,
}
