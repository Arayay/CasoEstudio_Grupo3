using Cfarm.Web.Infrastructure;

namespace Cfarm.Web.Models;

/// <summary>Cómo se presenta y exporta el valor de una columna.</summary>
public enum TipoColumna { Texto, Entero, Decimal, Moneda, Porcentaje, Fecha, FechaHora }

public record ColumnaReporte(string Titulo, TipoColumna Tipo = TipoColumna.Texto)
{
    public bool Numerica => Tipo is TipoColumna.Entero or TipoColumna.Decimal or TipoColumna.Moneda or TipoColumna.Porcentaje;
}

public record OpcionFiltro(string Valor, string Texto);

/// <summary>Filtro de un reporte. Tipo: date, select o text.</summary>
public record FiltroReporte(string Nombre, string Etiqueta, string Tipo, string? Valor,
    bool Obligatorio = false, IReadOnlyList<OpcionFiltro>? Opciones = null, string? TextoTodos = "Todos");

/// <summary>Entrada del catálogo de reportes: qué es, de qué historia sale y qué permisos lo abren.</summary>
public record DefinicionReporte(string Clave, string Titulo, string Historia, string Descripcion, string[] Permisos);

/// <summary>Resultado de un reporte, el mismo para la pantalla y para PDF, Excel y CSV.</summary>
public class ReporteVM
{
    public required DefinicionReporte Definicion { get; init; }
    public List<FiltroReporte> Filtros { get; } = [];
    public List<ColumnaReporte> Columnas { get; set; } = [];
    public List<object?[]> Filas { get; } = [];
    /// <summary>Fila de totales (opcional); null en las columnas sin total.</summary>
    public object?[]? Totales { get; set; }
    /// <summary>Indicadores que acompañan la tabla (etiqueta, valor ya formateado).</summary>
    public List<(string Etiqueta, string Valor)> Resumen { get; } = [];
    public List<string> Errores { get; } = [];
    public string MensajeExito { get; set; } = "Consulta realizada correctamente.";
    public string MensajeVacio { get; set; } = "No hay registros que coincidan con los filtros.";
    public string? Subtitulo { get; set; }
    public DateTime Generado { get; } = DateTime.Now;
    public string? GeneradoPor { get; set; }

    public bool Valido => Errores.Count == 0;
    public bool PuedeExportar => Valido && Filas.Count > 0;

    /// <summary>Filtros con valor, en texto, para mostrar debajo del título y en los archivos exportados.</summary>
    public IEnumerable<string> FiltrosAplicados => Filtros.Select(f =>
    {
        var texto = string.IsNullOrEmpty(f.Valor)
            ? f.TextoTodos ?? "—"
            : f.Tipo == "date" && DateOnly.TryParse(f.Valor, out var d) ? Fmt.Fecha(d)
            : f.Opciones?.FirstOrDefault(o => o.Valor == f.Valor)?.Texto ?? f.Valor;
        return $"{f.Etiqueta}: {texto}";
    });

    public static string Formatear(object? valor, TipoColumna tipo) => valor switch
    {
        null => "",
        string s => s,
        DateTime dt => tipo == TipoColumna.Fecha ? Fmt.Fecha(dt) : Fmt.FechaHora(dt),
        DateOnly d => Fmt.Fecha(d),
        int i when tipo == TipoColumna.Moneda => Fmt.Crc(i),
        int i => Fmt.Entero(i),
        decimal m => tipo switch
        {
            TipoColumna.Moneda => Fmt.Crc(m),
            TipoColumna.Porcentaje => Fmt.Numero(m, 2) + " %",
            TipoColumna.Entero => Fmt.Numero(m, 0),
            _ => Fmt.Numero(m, 2)
        },
        _ => valor.ToString() ?? ""
    };
}
