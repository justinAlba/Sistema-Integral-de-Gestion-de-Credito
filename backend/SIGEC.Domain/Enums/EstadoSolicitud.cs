namespace SIGEC.Domain.Enums;

/// <summary>Estados del flujo de una solicitud de crédito, de punta a punta.</summary>
public enum EstadoSolicitud
{
    Temporal = 1,
    Creada = 2,
    EnProceso = 3,
    Analisis = 4,
    Aceptada = 5,
    Rechazada = 6,
    Desembolsada = 7,
}
