using SIGEC.Domain.Servicios;
using Xunit;

namespace SIGEC.Tests;

/// <summary>Módulo 10 sobre 11 dígitos. Los pares válido/inválido se calcularon a mano (fuera
/// del sistema bajo prueba) aplicando el mismo algoritmo documentado, para no validar el
/// código contra sí mismo.</summary>
public class ValidadorCedulaDominicanaTests
{
    [Theory]
    [InlineData("00112345673")]
    [InlineData("001-1234567-3")] // con guiones, mismo número
    [InlineData("40225181870")]
    public void EsValida_AceptaCedulasConDigitoVerificadorCorrecto(string cedula) =>
        Assert.True(ValidadorCedulaDominicana.EsValida(cedula));

    [Theory]
    [InlineData("00112345670")] // mismo número, dígito verificador alterado
    [InlineData("40200005678")] // usado en curl de fases previas — no es una cédula válida real
    [InlineData("1234567890")] // 10 dígitos, falta uno
    [InlineData("123456789012")] // 12 dígitos, sobra uno
    [InlineData("")]
    [InlineData(null)]
    [InlineData("abcdefghijk")] // 11 caracteres, cero dígitos
    public void EsValida_RechazaCedulasInvalidas(string? cedula) =>
        Assert.False(ValidadorCedulaDominicana.EsValida(cedula));
}
