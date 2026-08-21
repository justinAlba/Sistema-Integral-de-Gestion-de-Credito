namespace SIGEC.Domain.Enums;

/// <summary>Clasifica a <see cref="Entities.EmpresaProveedora"/> — determina qué tipos de cargo
/// o seguro puede ofrecer razonablemente (una notaría no emite pólizas, por ejemplo), a título
/// informativo; no se valida en el mantenimiento de <see cref="Entities.ConfiguracionCargoSeguro"/>.</summary>
public enum TipoEmpresaProveedora
{
    Aseguradora = 1,
    Notaria = 2,
    Otro = 3,
}
