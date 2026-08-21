using SIGEC.Domain.Entities;

namespace SIGEC.API.Contracts.Buro;

/// <summary>Mapeo manual entidad ⇄ DTO. Sin AutoMapper, igual que Solicitudes/Clientes.</summary>
public static class BuroMappingExtensions
{
    public static ConsultaBuroDto ToDto(this ConsultaBuro consulta, bool reutilizada) => new()
    {
        Id = consulta.Id,
        ClienteId = consulta.ClienteId,
        SolicitudId = consulta.SolicitudId,
        Proveedor = consulta.Proveedor,
        Score = consulta.Score,
        FechaConsulta = consulta.FechaConsulta,
        MonedaLocalId = consulta.MonedaLocalId,
        TasaCambio = consulta.TasaCambio,
        CantidadCuentas = consulta.CantidadCuentas,
        Reutilizada = reutilizada,
        Cuentas = consulta.Cuentas.Select(c => c.ToDto()).ToList(),
    };

    public static CuentaBuroDto ToDto(this CuentaBuro cuenta) => new()
    {
        Id = cuenta.Id,
        AcreedorId = cuenta.AcreedorId,
        AcreedorNombre = cuenta.Acreedor?.Nombre,
        TipoProducto = cuenta.TipoProducto,
        NumeroCuenta = cuenta.NumeroCuenta,
        MonedaId = cuenta.MonedaId,
        LimiteCredito = cuenta.LimiteCredito,
        BalanceActual = cuenta.BalanceActual,
        BalanceEnMora = cuenta.BalanceEnMora,
        CuotaMinima = cuenta.CuotaMinima,
        FechaApertura = cuenta.FechaApertura,
        FechaCierre = cuenta.FechaCierre,
        Estatus = cuenta.Estatus,
        MontoMaximoAprobado = cuenta.MontoMaximoAprobado,
        EstaSaldada = cuenta.EstaSaldada,
        Comportamientos = cuenta.Comportamientos
            .OrderByDescending(c => c.AnioMes)
            .Select(c => new ComportamientoCuentaDto { AnioMes = c.AnioMes, Codigo = c.Codigo })
            .ToList(),
    };

    public static ConsentimientoBuroDto ToDto(this ConsentimientoBuro consentimiento) => new()
    {
        Id = consentimiento.Id,
        ClienteId = consentimiento.ClienteId,
        SolicitudId = consentimiento.SolicitudId,
        Medio = consentimiento.Medio,
        Alcance = consentimiento.Alcance,
        FechaOtorgamiento = consentimiento.FechaOtorgamiento,
        FechaVencimiento = consentimiento.FechaVencimiento,
        Revocado = consentimiento.Revocado,
    };
}
