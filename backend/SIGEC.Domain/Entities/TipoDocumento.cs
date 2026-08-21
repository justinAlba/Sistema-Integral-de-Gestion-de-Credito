namespace SIGEC.Domain.Entities;

/// <summary>Catálogo de tipos de documento exigibles al expediente o a la solicitud.</summary>
public class TipoDocumento
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    /// <summary>Se pide al expediente del socio.</summary>
    public bool AplicaACliente { get; set; }

    /// <summary>Se pide a la solicitud.</summary>
    public bool AplicaASolicitud { get; set; }

    /// <summary>Si es exigible salvo excepción.</summary>
    public bool ObligatorioPorDefecto { get; set; } = true;

    public ICollection<RequisitoDestino> RequisitosDestino { get; set; } = new List<RequisitoDestino>();
}
