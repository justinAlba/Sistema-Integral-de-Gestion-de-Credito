using SIGEC.Domain.Enums;
using SIGEC.Domain.Servicios;
using Xunit;

namespace SIGEC.Tests;

public class ClasificadorSituacionLaboralTests
{
    private static readonly DateOnly Hoy = new(2026, 8, 11);

    [Theory]
    [InlineData(SituacionLaboral.Empleado, "2024-08-11", "ESTABLE")] // exactamente 2 años
    [InlineData(SituacionLaboral.Empleado, "2025-01-01", "REGULAR")] // menos de 2 años
    [InlineData(SituacionLaboral.Independiente, "2010-01-01", "REGULAR")] // negocio antiguo, sigue REGULAR
    [InlineData(SituacionLaboral.Jubilado, null, "ESTABLE")]
    [InlineData(SituacionLaboral.Estudiante, null, "DEFICIENTE")]
    [InlineData(SituacionLaboral.Desempleado, null, "DEFICIENTE")]
    public void ClasificarParaScoring_DevuelveElCodigoEsperado(SituacionLaboral tipo, string? fecha, string esperado)
    {
        var fechaIngreso = fecha is null ? (DateOnly?)null : DateOnly.Parse(fecha);
        Assert.Equal(esperado, ClasificadorSituacionLaboral.ClasificarParaScoring(tipo, fechaIngreso, Hoy));
    }
}
