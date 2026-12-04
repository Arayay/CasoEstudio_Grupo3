using System.Security.Cryptography;

namespace Cfarm.Data;

/// <summary>
/// Cifrado de contraseñas con PBKDF2-SHA256 y sal aleatoria.
/// Formato guardado: PBKDF2-SHA256$iteraciones$sal(Base64)$hash(Base64).
/// </summary>
public static class ClaveSegura
{
    private const int Iteraciones = 100_000;
    private const int LargoSal = 16;
    private const int LargoHash = 32;

    public static string Cifrar(string clave)
    {
        var sal = RandomNumberGenerator.GetBytes(LargoSal);
        var hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, LargoHash);
        return $"PBKDF2-SHA256${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string clave, string guardado)
    {
        var partes = guardado.Split('$');
        if (partes.Length != 4 || partes[0] != "PBKDF2-SHA256" || !int.TryParse(partes[1], out var iteraciones))
        {
            return false;
        }

        var sal = Convert.FromBase64String(partes[2]);
        var esperado = Convert.FromBase64String(partes[3]);
        var calculado = Rfc2898DeriveBytes.Pbkdf2(clave, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);

        // Comparación en tiempo constante para no revelar información por el tiempo de respuesta.
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
