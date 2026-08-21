using MediatR;
using SIGEC.API.Contracts.CargosSeguros;

namespace SIGEC.API.CQRS.Queries.CargosSeguros;

public record ObtenerEmpresasProveedorasQuery() : IRequest<IReadOnlyList<EmpresaProveedoraDto>>;

public record ObtenerTiposCargoSeguroQuery() : IRequest<IReadOnlyList<TipoCargoSeguroDto>>;

public record ObtenerConfiguracionesCargoSeguroQuery() : IRequest<IReadOnlyList<ConfiguracionCargoSeguroDto>>;

/// <summary>Previsualiza cuánto quedaría la cuota mensual antes de asignar la configuración a una
/// condición — misma fórmula que aplica <see cref="Domain.Servicios.GeneradorAmortizacion"/> al
/// desembolsar (capital × % / plazo).</summary>
public record CalcularCargoSeguroQuery(CalcularCargoSeguroRequest Datos) : IRequest<CalculoCargoSeguroDto>;
