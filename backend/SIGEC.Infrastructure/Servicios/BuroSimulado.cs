using SIGEC.Domain.Enums;
using SIGEC.Domain.Interfaces;

namespace SIGEC.Infrastructure.Servicios;

/// <summary>
/// Implementación simulada de <see cref="IProveedorBuro"/> (Fase 4). Genera datos ficticios
/// pero coherentes y deterministas por cliente: la semilla del <see cref="Random"/> sale del
/// hash del <c>ClienteId</c>, así que el mismo cliente siempre produce el mismo score y las
/// mismas cuentas dentro de un mismo "run" simulado — necesario para que las pruebas sean
/// reproducibles. Nunca usa datos reales de personas (Ley 172-13): todo es sintético.
/// </summary>
public class BuroSimulado : IProveedorBuro
{
    public Task<ReporteBuro> ConsultarAsync(
        Guid clienteId,
        IReadOnlyList<int> acreedoresDisponiblesIds,
        IReadOnlyList<int> monedasDisponiblesIds,
        CancellationToken cancellationToken)
    {
        if (acreedoresDisponiblesIds.Count == 0)
        {
            throw new InvalidOperationException("No hay acreedores sembrados para simular el buró.");
        }
        if (monedasDisponiblesIds.Count == 0)
        {
            throw new InvalidOperationException("No hay monedas sembradas para simular el buró.");
        }

        var semilla = SemillaDesdeGuid(clienteId);
        var random = new Random(semilla);

        // Escala DataCrédito 150-950.
        var score = 150 + random.Next(0, 801);

        var cantidadCuentas = random.Next(2, 6); // 2..5
        var cuentas = new List<CuentaBuroGenerada>(cantidadCuentas);
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        for (var i = 0; i < cantidadCuentas; i++)
        {
            var acreedorId = acreedoresDisponiblesIds[random.Next(acreedoresDisponiblesIds.Count)];
            var monedaId = monedasDisponiblesIds[random.Next(monedasDisponiblesIds.Count)];
            var tipoProducto = (TipoProductoBuro)random.Next(1, 6); // 1..5

            // Antigüedad variada: entre 3 meses y 8 años, para que Meses de Experiencia tenga sentido.
            var mesesAntiguedad = random.Next(3, 97);
            var fechaApertura = hoy.AddMonths(-mesesAntiguedad);

            var limiteCredito = tipoProducto is TipoProductoBuro.Tarjeta or TipoProductoBuro.Linea
                ? Math.Round((decimal)(random.Next(10_000, 300_000)), 2)
                : (decimal?)null;

            var balanceActual = Math.Round((decimal)(random.Next(0, 200_000)), 2);

            // El historial mensual es la fuente de verdad: el estatus/balance en mora de la
            // cuenta se deriva de él (más abajo), no se sortea aparte — así el resumen siempre
            // concuerda con el mes más reciente de la grilla de 24 meses.
            var comportamientos = GenerarComportamiento24Meses(random, hoy, out var codigoActual);

            var balanceEnMora = codigoActual == 0
                ? 0m
                : Math.Round(balanceActual * (decimal)Math.Min(0.1 + 0.12 * codigoActual + random.NextDouble() * 0.1, 0.95), 2);

            var cuotaMinima = Math.Round(balanceActual * 0.03m + (decimal)random.Next(500, 3000), 2);

            var estatus = codigoActual switch
            {
                0 => EstatusCuentaBuro.AlDia,
                1 => EstatusCuentaBuro.Mora30,
                2 => EstatusCuentaBuro.Mora60,
                _ => EstatusCuentaBuro.Mora90Mas,
            };

            var montoMaximoAprobado = Math.Round(balanceActual + (decimal)random.Next(0, 100_000), 2);
            var estaSaldada = random.Next(0, 6) == 0; // alguna cuenta ya saldada
            var fechaCierre = estaSaldada ? hoy.AddMonths(-random.Next(0, 6)) : (DateOnly?)null;

            // Una cuenta saldada quedó al día desde que cerró: fuerza a 0 los meses posteriores
            // al cierre para que la grilla no siga mostrando atraso en una cuenta ya pagada.
            if (estaSaldada)
            {
                comportamientos = ForzarAlDiaTrasCierre(comportamientos, fechaCierre!.Value);
            }

            cuentas.Add(new CuentaBuroGenerada(
                AcreedorId: acreedorId,
                TipoProducto: tipoProducto,
                NumeroCuenta: $"****{random.Next(1000, 9999)}",
                MonedaId: monedaId,
                LimiteCredito: limiteCredito,
                BalanceActual: estaSaldada ? 0m : balanceActual,
                BalanceEnMora: estaSaldada ? 0m : balanceEnMora,
                CuotaMinima: estaSaldada ? 0m : cuotaMinima,
                FechaApertura: fechaApertura,
                FechaCierre: fechaCierre,
                Estatus: estaSaldada ? EstatusCuentaBuro.AlDia : estatus,
                MontoMaximoAprobado: montoMaximoAprobado,
                EstaSaldada: estaSaldada,
                Comportamientos: comportamientos));
        }

        return Task.FromResult(new ReporteBuro(score, cuentas));
    }

    /// <summary>
    /// 24 filas, período AAAAMM de los últimos 24 meses. Cada código es un tramo de 30 días de
    /// atraso (0 = al día, 1 = 30 días, ..., 7 = 181 días o más — ver la leyenda del frontend en
    /// <c>BuroDetalle.tsx</c>). Igual que en un buró real, la trayectoria se construye mes a mes
    /// en orden cronológico: de un mes al siguiente el código sólo puede subir un tramo (si la
    /// cuenta sigue sin pagar), quedarse igual (pago parcial/mínimo) o caer a 0 (se puso al día)
    /// — nunca saltar varios tramos de golpe. Además, rara vez un mes puntual no tiene historial
    /// reportado (NULL), sin que eso implique un salto real en la mora.
    /// </summary>
    /// <param name="codigoActual">
    /// El código real (sin el posible hueco de "historial no disponible") del mes más reciente —
    /// se usa para que el estatus y el balance en mora de la cuenta concuerden con la grilla.
    /// </param>
    private static List<ComportamientoMensualGenerado> GenerarComportamiento24Meses(
        Random random, DateOnly hoy, out byte codigoActual)
    {
        const int cantidadMeses = 24;

        // Trayectoria en orden cronológico: índice 0 = hace 24 meses, índice 23 = el mes actual.
        var trayectoria = new byte[cantidadMeses];
        byte actual = 0;
        for (var i = 0; i < cantidadMeses; i++)
        {
            var dado = random.Next(0, 100);
            if (actual == 0)
            {
                actual = dado < 90 ? (byte)0 : (byte)1; // 10% de probabilidad de entrar en mora este mes
            }
            else if (dado < 45)
            {
                actual = 0; // se pone al día (paga lo atrasado)
            }
            else if (dado < 80)
            {
                // se mantiene en el mismo tramo (pago parcial/mínimo, sigue en mora)
            }
            else
            {
                actual = (byte)Math.Min(actual + 1, 7); // sigue sin pagar: avanza un tramo (30 días más)
            }
            trayectoria[i] = actual;
        }

        codigoActual = trayectoria[cantidadMeses - 1];

        var meses = new List<ComportamientoMensualGenerado>(cantidadMeses);
        for (var offset = 0; offset < cantidadMeses; offset++)
        {
            var fecha = hoy.AddMonths(-offset);
            var anioMes = fecha.Year * 100 + fecha.Month;
            byte? codigo = trayectoria[cantidadMeses - 1 - offset];

            if (random.Next(0, 100) < 5)
            {
                codigo = null; // historial no disponible ese mes puntual
            }

            meses.Add(new ComportamientoMensualGenerado(anioMes, codigo));
        }
        return meses;
    }

    /// <summary>
    /// Fuerza a 0 (al día) los meses del historial a partir de la fecha de cierre: una cuenta
    /// saldada no puede seguir mostrando atraso en los meses posteriores a haberse pagado.
    /// </summary>
    private static List<ComportamientoMensualGenerado> ForzarAlDiaTrasCierre(
        List<ComportamientoMensualGenerado> comportamientos, DateOnly fechaCierre)
    {
        var anioMesCierre = fechaCierre.Year * 100 + fechaCierre.Month;
        return comportamientos
            .Select(mes => mes.AnioMes >= anioMesCierre ? mes with { Codigo = 0 } : mes)
            .ToList();
    }

    /// <summary>Convierte el Guid del cliente en un entero determinista para sembrar el Random.</summary>
    private static int SemillaDesdeGuid(Guid clienteId)
    {
        var bytes = clienteId.ToByteArray();
        var hash = 17;
        foreach (var b in bytes)
        {
            unchecked
            {
                hash = hash * 31 + b;
            }
        }
        return hash & int.MaxValue; // Random exige semilla no negativa razonable, aunque acepta negativos igual — se evita por claridad.
    }
}
