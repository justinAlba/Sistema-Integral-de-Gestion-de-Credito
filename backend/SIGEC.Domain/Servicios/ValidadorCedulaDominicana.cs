namespace SIGEC.Domain.Servicios;

/// <summary>
/// Validador local del dígito verificador de la cédula dominicana (docs/PLAN-Motor-Capacidad-
/// Pago.md § "7. Validación de cédula (JCE)"): matemática pura, módulo 10 sobre 11 dígitos, no
/// depende de terceros. Los primeros 10 dígitos se ponderan alternando ×1/×2; si el producto
/// pasa de 9 se suman sus propios dígitos (equivalente a restarle 9); el dígito verificador es
/// el complemento a 10 de esa suma módulo 10.
/// </summary>
public static class ValidadorCedulaDominicana
{
    private static readonly int[] Pesos = [1, 2, 1, 2, 1, 2, 1, 2, 1, 2];

    /// <summary>Acepta con o sin guiones (<c>001-1234567-8</c> o <c>00112345678</c>).</summary>
    public static bool EsValida(string? numeroCedula)
    {
        if (string.IsNullOrWhiteSpace(numeroCedula))
        {
            return false;
        }

        var digitos = numeroCedula.Where(char.IsDigit).ToArray();
        if (digitos.Length != 11)
        {
            return false;
        }

        var suma = 0;
        for (var i = 0; i < 10; i++)
        {
            var producto = (digitos[i] - '0') * Pesos[i];
            suma += producto > 9 ? producto - 9 : producto;
        }

        var verificadorEsperado = (10 - suma % 10) % 10;
        var verificadorReal = digitos[10] - '0';
        return verificadorEsperado == verificadorReal;
    }
}
