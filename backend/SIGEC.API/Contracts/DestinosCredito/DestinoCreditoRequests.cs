using System.ComponentModel.DataAnnotations;

namespace SIGEC.API.Contracts.DestinosCredito;

/// <summary>
/// Alta de un destino de crédito (finalidad del préstamo). <c>FactorCapacidad</c> no se recibe
/// aquí — lo deriva el servidor de los seis atributos booleanos con
/// <c>CalculadoraFactorCapacidadDestino</c> (docs/DICCIONARIO-DATOS.md § DestinosCredito): no es
/// un número que el administrador escriba a ojo. <c>PuntajeScoring</c> sí es del administrador:
/// es el puntaje del indicador FINALIDAD que <c>MotorScoring</c> usa directo (ver
/// <c>ValorVariable.PuntajeDirecto</c>) — puntúa desde la próxima evaluación, sin tocar el
/// modelo de scoring aparte.
/// </summary>
public class CrearDestinoCreditoRequest
{
    [Required, MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public bool BienSeAprecia { get; set; }
    public bool BienSeConsume { get; set; }
    public bool SirveComoGarantia { get; set; }
    public bool GeneraGastosRecurrentes { get; set; }
    public bool EsProductivo { get; set; }
    public bool EsDiscrecional { get; set; }

    /// <summary>No entra en la fórmula de <c>FactorCapacidad</c> — dispara <c>RequiereSeguro</c> en su lugar.</summary>
    public bool RiesgoDeterioro { get; set; }

    /// <summary>Cancela deudas existentes. Habilita la consolidación.</summary>
    public bool PermiteReintegro { get; set; }

    public bool RequiereGarantia { get; set; }
    public bool RequiereSeguro { get; set; }
    public bool RequiereEvidenciaUso { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PuntajeScoring { get; set; }
}

public class ActualizarDestinoCreditoRequest : CrearDestinoCreditoRequest
{
}
