using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;

namespace SIGEC.Domain.Servicios;

/// <summary>
/// Consistencia entre TipoPersona y el resto del bloque de identidad — ver
/// docs/PLAN-Persona-Fisica-Juridica.md. Servicio de dominio puro (sin EF/HTTP), igual patrón
/// que ValidadorCedulaDominicana: se llama desde CrearClienteHandler/ActualizarClienteHandler
/// antes de tocar la base, para un 400 claro en vez de dejar que reviente el CHECK constraint.
/// </summary>
public static class ValidadorTipoPersona
{
    public static void Validar(
        TipoPersona tipoPersona, TipoDocumentoIdentidad tipoDocumento,
        DateOnly? fechaNacimiento, Sexo? sexo, EstadoCivil? estadoCivil)
    {
        if (tipoPersona == TipoPersona.Fisica)
        {
            if (tipoDocumento == TipoDocumentoIdentidad.Rnc)
            {
                throw new TipoPersonaInconsistenteException(
                    "Una persona física no puede tener RNC como tipo de documento — usa cédula o pasaporte. " +
                    "Si además tiene RNC propio como comerciante, va en el campo RNC aparte.");
            }
            if (fechaNacimiento is null || sexo is null || estadoCivil is null)
            {
                throw new TipoPersonaInconsistenteException(
                    "Fecha de nacimiento, sexo y estado civil son obligatorios para una persona física.");
            }
        }
        else // Juridica
        {
            if (tipoDocumento != TipoDocumentoIdentidad.Rnc)
            {
                throw new TipoPersonaInconsistenteException(
                    "Una persona jurídica debe registrarse con RNC como tipo de documento — una empresa no tiene cédula.");
            }
        }
    }
}
