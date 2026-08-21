namespace SIGEC.Domain.Enums;

/// <summary>
/// Tipología legal de Persona Expuesta Políticamente (Ley 155-17 contra el lavado de activos).
/// Sólo tiene sentido cuando <see cref="Entities.Cliente.EsPep"/> es verdadero.
/// </summary>
public enum TipoPep
{
    Nacional = 1,
    Extranjero = 2,
    OrganismoInternacional = 3,
    FamiliarOAsociadoCercano = 4,
}
