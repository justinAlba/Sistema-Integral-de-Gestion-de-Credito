namespace SIGEC.API.Contracts.Identidad;

public record ValidarCedulaRequest(string NumeroCedula, Guid? ClienteId);

public record ValidacionCedulaDto(
    Guid Id, string NumeroCedula, bool DigitoVerificadorValido, bool ConsultaJceRealizada,
    bool? VigenteEnJce, string Proveedor, DateTime FechaConsulta);
