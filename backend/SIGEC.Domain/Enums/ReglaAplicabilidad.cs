namespace SIGEC.Domain.Enums;

/// <summary>Decide si una variable de scoring aplica a la solicitud. Nunca lo decide el analista a mano.</summary>
public enum ReglaAplicabilidad
{
    Siempre = 1,
    SiExigeGarantia = 2,
    SiAdmiteInicial = 3,
    SiHayHistorialInterno = 4,
    SiBuroReportaCuentas = 5,
}
