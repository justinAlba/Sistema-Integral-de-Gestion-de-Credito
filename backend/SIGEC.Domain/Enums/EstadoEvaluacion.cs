namespace SIGEC.Domain.Enums;

/// <summary>El estado "Vencida" se deriva en tiempo de lectura, no se persiste.</summary>
public enum EstadoEvaluacion
{
    SinEvaluar = 1,
    EnProceso = 2,
    Completa = 3,
}
