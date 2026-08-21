namespace SIGEC.Domain.Entities;

/// <summary>
/// Finalidad del préstamo. Los seis atributos booleanos (<see cref="BienSeAprecia"/>
/// a <see cref="EsDiscrecional"/>) derivan <see cref="FactorCapacidad"/> mediante
/// la función del dominio (§4.4 del plan); se almacena calculado para poder auditarlo.
/// </summary>
public class DestinoCredito
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>El bien resultante gana valor con el tiempo.</summary>
    public bool BienSeAprecia { get; set; }

    /// <summary>No queda bien alguno.</summary>
    public bool BienSeConsume { get; set; }

    /// <summary>El bien es embargable y respalda la deuda.</summary>
    public bool SirveComoGarantia { get; set; }

    /// <summary>Suma costos al presupuesto (seguro, combustible).</summary>
    public bool GeneraGastosRecurrentes { get; set; }

    /// <summary>Genera ingreso dentro del plazo del préstamo.</summary>
    public bool EsProductivo { get; set; }

    /// <summary>Gasto aplazable sin consecuencia.</summary>
    public bool EsDiscrecional { get; set; }

    /// <summary>El bien puede perderse o dañarse. No afecta el factor;
    /// dispara <see cref="RequiereSeguro"/>.</summary>
    public bool RiesgoDeterioro { get; set; }

    /// <summary>Cancela deudas existentes. Habilita la consolidación.</summary>
    public bool PermiteReintegro { get; set; }

    /// <summary>Factor derivado, acotado a [0.90, 1.05].</summary>
    public decimal FactorCapacidad { get; set; } = 1.0000m;

    /// <summary>El destino exige colateral.</summary>
    public bool RequiereGarantia { get; set; }

    /// <summary>El destino exige póliza.</summary>
    public bool RequiereSeguro { get; set; }

    /// <summary>Exige comprobar el uso del dinero.</summary>
    public bool RequiereEvidenciaUso { get; set; }

    /// <summary>Puntos del indicador Finalidad.</summary>
    public decimal PuntajeScoring { get; set; }

    public ICollection<RequisitoDestino> RequisitosDestino { get; set; } = new List<RequisitoDestino>();
}
