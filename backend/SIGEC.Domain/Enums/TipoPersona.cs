namespace SIGEC.Domain.Enums;

/// <summary>
/// Persona física (individuo) o jurídica (empresa) — hallazgo Advansys/GE_CLIE (19,006 físicas,
/// 22 jurídicas reales, ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §1). SIGEC modelaba todo
/// implícitamente como persona física (Nombres/Apellidos/FechaNacimiento/Sexo/EstadoCivil);
/// esto separa el caso jurídico, donde esos cuatro últimos no aplican y el documento de
/// identidad es <see cref="TipoDocumentoIdentidad.Rnc"/>, no cédula.
/// </summary>
public enum TipoPersona
{
    Fisica = 1,
    Juridica = 2,
}
