using SIGEC.Infrastructure.Servicios;

namespace SIGEC.Tests;

/// <summary>
/// Fase 4: el proveedor simulado debe ser determinista por cliente y nunca violar los CHECK
/// de la base (Score 150-950, Codigo 0-7 o NULL).
/// </summary>
public class BuroSimuladoTests
{
    private static readonly List<int> AcreedoresIds = Enumerable.Range(1, 10).ToList();
    private static readonly List<int> MonedasIds = new() { 1, 2 };

    [Fact]
    public async Task ConsultarAsync_MismoCliente_ProduceMismoScoreYCuentas()
    {
        var proveedor = new BuroSimulado();
        var clienteId = Guid.NewGuid();

        var reporte1 = await proveedor.ConsultarAsync(clienteId, AcreedoresIds, MonedasIds, CancellationToken.None);
        var reporte2 = await proveedor.ConsultarAsync(clienteId, AcreedoresIds, MonedasIds, CancellationToken.None);

        Assert.Equal(reporte1.Score, reporte2.Score);
        Assert.Equal(reporte1.Cuentas.Count, reporte2.Cuentas.Count);
        for (var i = 0; i < reporte1.Cuentas.Count; i++)
        {
            Assert.Equal(reporte1.Cuentas[i].AcreedorId, reporte2.Cuentas[i].AcreedorId);
            Assert.Equal(reporte1.Cuentas[i].BalanceActual, reporte2.Cuentas[i].BalanceActual);
            Assert.Equal(reporte1.Cuentas[i].Comportamientos.Count, reporte2.Cuentas[i].Comportamientos.Count);
        }
    }

    [Fact]
    public async Task ConsultarAsync_ClientesDistintos_ProducenDatosDistintos()
    {
        var proveedor = new BuroSimulado();

        var reporteA = await proveedor.ConsultarAsync(Guid.NewGuid(), AcreedoresIds, MonedasIds, CancellationToken.None);
        var reporteB = await proveedor.ConsultarAsync(Guid.NewGuid(), AcreedoresIds, MonedasIds, CancellationToken.None);

        // No es matemáticamente imposible que coincidan, pero extremadamente improbable — sirve
        // como señal de que la semilla realmente varía por cliente.
        Assert.False(reporteA.Score == reporteB.Score && reporteA.Cuentas.Count == reporteB.Cuentas.Count);
    }

    [Fact]
    public async Task ConsultarAsync_RespetaRangosDeLosCheckDeLaBase()
    {
        var proveedor = new BuroSimulado();

        for (var i = 0; i < 50; i++)
        {
            var reporte = await proveedor.ConsultarAsync(Guid.NewGuid(), AcreedoresIds, MonedasIds, CancellationToken.None);

            Assert.InRange(reporte.Score, 150, 950);
            Assert.InRange(reporte.Cuentas.Count, 2, 5);

            foreach (var cuenta in reporte.Cuentas)
            {
                Assert.Equal(24, cuenta.Comportamientos.Count);
                foreach (var mes in cuenta.Comportamientos)
                {
                    if (mes.Codigo is not null)
                    {
                        Assert.InRange(mes.Codigo.Value, (byte)0, (byte)7);
                    }
                }
            }
        }
    }

    /// <summary>
    /// El vector de 24 meses debe ser una trayectoria real, no códigos independientes por mes:
    /// de un mes al siguiente el código sólo puede subir un tramo, mantenerse, o caer a 0 —
    /// nunca saltar varios tramos de golpe (ver la nota de comportamiento histórico reportada
    /// en la vista de detalle de buró). Sólo se compara contra el mes calendario inmediatamente
    /// anterior cuando ambos tienen código conocido: un hueco de "historial no disponible" en
    /// medio puede ocultar más de un paso real y no cuenta como salto.
    /// </summary>
    [Fact]
    public async Task ConsultarAsync_ComportamientoMensual_NuncaSaltaMasDeUnTramo()
    {
        var proveedor = new BuroSimulado();

        for (var i = 0; i < 50; i++)
        {
            var reporte = await proveedor.ConsultarAsync(Guid.NewGuid(), AcreedoresIds, MonedasIds, CancellationToken.None);

            foreach (var cuenta in reporte.Cuentas)
            {
                var cronologico = cuenta.Comportamientos.OrderBy(m => m.AnioMes).ToList();
                for (var mesIdx = 1; mesIdx < cronologico.Count; mesIdx++)
                {
                    var anterior = cronologico[mesIdx - 1].Codigo;
                    var actual = cronologico[mesIdx].Codigo;
                    if (anterior is null || actual is null)
                    {
                        continue; // hueco de "historial no disponible": no se puede validar el paso
                    }

                    Assert.True(
                        actual == 0 || actual <= anterior + 1,
                        $"Cuenta {cuenta.NumeroCuenta}: {cronologico[mesIdx - 1].AnioMes}={anterior} -> {cronologico[mesIdx].AnioMes}={actual} salta más de un tramo.");
                }
            }
        }
    }
}
