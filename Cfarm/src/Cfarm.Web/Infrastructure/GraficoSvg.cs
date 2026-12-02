using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Html;

namespace Cfarm.Web.Infrastructure;

/// <summary>Gráfico de líneas en SVG generado en el servidor, con banda de rango aceptable.</summary>
public static class GraficoSvg
{
    private const int Ancho = 640, Alto = 180, MargenIzq = 40, MargenDer = 10, MargenSup = 10, MargenInf = 24;

    public static IHtmlContent Lineas(IReadOnlyList<(DateTime Fecha, decimal Valor)> puntos,
        decimal rangoMin, decimal rangoMax, string descripcion, bool azul = false)
    {
        if (puntos.Count < 2) return HtmlString.Empty;

        var min = Math.Min(rangoMin, puntos.Min(p => p.Valor)) - 2;
        var max = Math.Max(rangoMax, puntos.Max(p => p.Valor)) + 2;
        var inv = CultureInfo.InvariantCulture;

        double Y(decimal v) => MargenSup + (Alto - MargenSup - MargenInf) * (double)((max - v) / (max - min));
        double X(int i) => MargenIzq + (Ancho - MargenIzq - MargenDer) * i / (double)(puntos.Count - 1);
        string N(double v) => v.ToString("0.#", inv);

        var coords = string.Join(" ", puntos.Select((p, i) => N(X(i)) + "," + N(Y(p.Valor))));
        var yMax = Y(rangoMax);
        var yMin = Y(rangoMin);
        var base_ = Alto - MargenInf;

        var sb = new StringBuilder();
        sb.Append($"<svg class=\"grafico\" viewBox=\"0 0 {Ancho} {Alto}\" role=\"img\" aria-label=\"{WebUtility.HtmlEncode(descripcion)}\">");
        sb.Append($"<rect class=\"rango\" x=\"{MargenIzq}\" y=\"{N(yMax)}\" width=\"{Ancho - MargenIzq - MargenDer}\" height=\"{N(yMin - yMax)}\"/>");
        sb.Append($"<line class=\"eje\" x1=\"{MargenIzq}\" y1=\"{base_}\" x2=\"{Ancho - MargenDer}\" y2=\"{base_}\"/>");
        sb.Append($"<text x=\"4\" y=\"{N(yMax + 4)}\">{rangoMax.ToString("0.#", inv)}</text>");
        sb.Append($"<text x=\"4\" y=\"{N(yMin + 4)}\">{rangoMin.ToString("0.#", inv)}</text>");
        sb.Append($"<text x=\"{MargenIzq}\" y=\"{Alto - 6}\">{Fmt.Hora(puntos[0].Fecha)}</text>");
        sb.Append($"<text x=\"{Ancho - MargenDer - 34}\" y=\"{Alto - 6}\">{Fmt.Hora(puntos[^1].Fecha)}</text>");
        sb.Append($"<polyline class=\"linea{(azul ? " azul" : "")}\" points=\"{coords}\"/>");
        sb.Append("</svg>");
        return new HtmlString(sb.ToString());
    }
}
