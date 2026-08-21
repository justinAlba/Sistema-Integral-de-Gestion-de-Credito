namespace SIGEC.Domain.Entities;

/// <summary>Puente destino → tipo de documento exigido. Alimenta el checklist
/// de la etapa 2 del flujo.</summary>
public class RequisitoDestino
{
    public int DestinoCreditoId { get; set; }
    public DestinoCredito DestinoCredito { get; set; } = null!;

    public int TipoDocumentoId { get; set; }
    public TipoDocumento TipoDocumento { get; set; } = null!;

    /// <summary>Bloqueante o sólo recomendado.</summary>
    public bool Obligatorio { get; set; } = true;

    /// <summary>Sólo se exige a partir de este monto. Nulo = siempre.</summary>
    public decimal? MontoDesde { get; set; }
}
