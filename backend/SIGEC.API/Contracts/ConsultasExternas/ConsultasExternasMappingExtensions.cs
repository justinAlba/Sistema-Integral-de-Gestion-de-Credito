using System.Text.Json;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Interfaces;

namespace SIGEC.API.Contracts.ConsultasExternas;

public static class ConsultasExternasMappingExtensions
{
    public static ConsultaExternaBuroDto ToDto(
        this ConsultaExternaBuro consulta, bool reutilizada, IReadOnlyDictionary<int, string>? nombresAcreedores = null)
    {
        var dto = new ConsultaExternaBuroDto
        {
            Id = consulta.Id,
            NumeroCedula = consulta.NumeroCedula,
            ClienteId = consulta.ClienteId,
            Proveedor = consulta.Proveedor,
            Score = consulta.Score,
            CantidadCuentas = consulta.CantidadCuentas,
            FechaConsulta = consulta.FechaConsulta,
            Reutilizada = reutilizada,
        };

        if (string.IsNullOrWhiteSpace(consulta.RespuestaCruda))
        {
            return dto;
        }

        var reporte = JsonSerializer.Deserialize<ReporteBuro>(consulta.RespuestaCruda);
        if (reporte is null)
        {
            return dto;
        }

        dto.Cuentas = reporte.Cuentas.Select((c, indice) => new CuentaExternaBuroDto
        {
            Id = $"{consulta.Id}-{indice}",
            AcreedorId = c.AcreedorId,
            AcreedorNombre = nombresAcreedores != null && nombresAcreedores.TryGetValue(c.AcreedorId, out var nombre)
                ? nombre
                : null,
            TipoProducto = c.TipoProducto,
            NumeroCuenta = c.NumeroCuenta,
            MonedaId = c.MonedaId,
            LimiteCredito = c.LimiteCredito,
            BalanceActual = c.BalanceActual,
            BalanceEnMora = c.BalanceEnMora,
            CuotaMinima = c.CuotaMinima,
            FechaApertura = c.FechaApertura,
            FechaCierre = c.FechaCierre,
            Estatus = c.Estatus,
            MontoMaximoAprobado = c.MontoMaximoAprobado,
            EstaSaldada = c.EstaSaldada,
            Comportamientos = c.Comportamientos
                .Select(m => new ComportamientoExternoDto { AnioMes = m.AnioMes, Codigo = m.Codigo })
                .ToList(),
        }).ToList();

        return dto;
    }
}
