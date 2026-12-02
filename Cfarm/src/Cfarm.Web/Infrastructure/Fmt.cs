using System.Globalization;

namespace Cfarm.Web.Infrastructure;

/// <summary>Formatos de presentación definidos en el DN01 4.5.2: ₡, dd/MM/aaaa y 24 horas.</summary>
public static class Fmt
{
    private static readonly CultureInfo Cr = CultureInfo.GetCultureInfo("es-CR");
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Crc(decimal valor) => "₡" + valor.ToString("N2", Cr);
    public static string Numero(decimal valor, int decimales = 1) => valor.ToString("N" + decimales, Cr);
    public static string Entero(int valor) => valor.ToString("N0", Cr);
    public static string Fecha(DateTime fecha) => fecha.ToString("dd/MM/yyyy", Inv);
    public static string Fecha(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", Inv);
    public static string FechaHora(DateTime fecha) => fecha.ToString("dd/MM/yyyy HH:mm", Inv);
    public static string Hora(DateTime fecha) => fecha.ToString("HH:mm", Inv);

    public static string Hace(DateTime fecha)
    {
        var dif = DateTime.Now - fecha;
        if (dif.TotalMinutes < 1) return "hace un momento";
        if (dif.TotalMinutes < 60) return $"hace {(int)dif.TotalMinutes} min";
        if (dif.TotalHours < 24) return $"hace {(int)dif.TotalHours} h";
        return $"hace {(int)dif.TotalDays} d";
    }
}
