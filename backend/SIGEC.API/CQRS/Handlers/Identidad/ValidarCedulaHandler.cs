using MediatR;
using SIGEC.API.Contracts.Identidad;
using SIGEC.API.CQRS.Commands.Identidad;

namespace SIGEC.API.CQRS.Handlers.Identidad;

public class ValidarCedulaHandler : IRequestHandler<ValidarCedulaCommand, ValidacionCedulaDto>
{
    private readonly ValidacionCedulaService _validacionCedula;

    public ValidarCedulaHandler(ValidacionCedulaService validacionCedula)
    {
        _validacionCedula = validacionCedula;
    }

    public async Task<ValidacionCedulaDto> Handle(ValidarCedulaCommand request, CancellationToken cancellationToken)
    {
        var registro = await _validacionCedula.ValidarYRegistrarAsync(
            request.Datos.NumeroCedula, request.Datos.ClienteId, cancellationToken);

        return new ValidacionCedulaDto(
            registro.Id, registro.NumeroCedula, registro.DigitoVerificadorValido, registro.ConsultaJceRealizada,
            registro.VigenteEnJce, registro.Proveedor, registro.FechaConsulta);
    }
}
