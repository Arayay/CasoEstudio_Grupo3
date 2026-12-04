using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

/// <summary>
/// Exporta un <see cref="ReporteVM"/> a CSV, XLSX (Office Open XML) y PDF sin librerías externas.
/// Los tres archivos llevan el título, los filtros aplicados, la fecha de generación y el usuario.
/// </summary>
public static class ExportadorReportes
{
    public record Archivo(byte[] Contenido, string TipoMime, string Nombre);

    public static Archivo? Exportar(ReporteVM vm, string? formato)
    {
        var nombre = $"{vm.Definicion.Clave}_{vm.Generado:yyyyMMdd_HHmm}";
        return formato?.ToLowerInvariant() switch
        {
            "csv" => new(Csv(vm), "text/csv; charset=utf-8", nombre + ".csv"),
            "xlsx" => new(Xlsx(vm), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombre + ".xlsx"),
            "pdf" => new(Pdf(vm), "application/pdf", nombre + ".pdf"),
            _ => null
        };
    }

    private static IEnumerable<string> Encabezado(ReporteVM vm)
    {
        yield return vm.Definicion.Historia.StartsWith("REP-") ? $"{vm.Definicion.Titulo} ({vm.Definicion.Historia})" : vm.Definicion.Titulo;
        if (vm.Subtitulo is not null) yield return vm.Subtitulo;
        yield return "Filtros: " + string.Join(" · ", vm.FiltrosAplicados);
        yield return $"Generado el {vm.Generado:dd/MM/yyyy HH:mm} por {vm.GeneradoPor ?? "—"}";
    }

    // ───────────────────────── CSV ─────────────────────────

    /// <summary>CSV RFC 4180 en UTF-8 con BOM; números con punto decimal y fechas ISO para que cualquier programa los lea.</summary>
    public static byte[] Csv(ReporteVM vm)
    {
        var sb = new StringBuilder();
        void Linea(IEnumerable<string> celdas) => sb.Append(string.Join(',', celdas.Select(Comillas))).Append("\r\n");

        foreach (var l in Encabezado(vm)) Linea([l]);
        sb.Append("\r\n");
        Linea(vm.Columnas.Select(c => c.Titulo));
        foreach (var f in vm.Filas) Linea(f.Select(ValorPlano));
        if (vm.Totales is not null) Linea(vm.Totales.Select(ValorPlano));

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())];

        static string Comillas(string s) =>
            s.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }

    private static string ValorPlano(object? v) => v switch
    {
        null => "",
        DateTime d => d.TimeOfDay == TimeSpan.Zero ? d.ToString("yyyy-MM-dd") : d.ToString("yyyy-MM-dd HH:mm"),
        DateOnly d => d.ToString("yyyy-MM-dd"),
        decimal m => m.ToString("0.00", CultureInfo.InvariantCulture),
        IFormattable n => n.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? ""
    };

    // ───────────────────────── XLSX ─────────────────────────

    /// <summary>Libro de Excel mínimo (una hoja) con encabezado en negrita, formatos numéricos y fechas reales.</summary>
    public static byte[] Xlsx(ReporteVM vm)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Parte(string ruta, string xml)
            {
                using var w = new StreamWriter(zip.CreateEntry(ruta, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
                w.Write(xml);
            }

            Parte("[Content_Types].xml",
                """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/><Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/></Types>""");
            Parte("_rels/.rels",
                """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
            Parte("xl/workbook.xml",
                """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Reporte" sheetId="1" r:id="rId1"/></sheets></workbook>""");
            Parte("xl/_rels/workbook.xml.rels",
                """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/><Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/></Relationships>""");
            // Estilos: 0 normal · 1 título · 2 encabezado · 3 entero · 4 moneda · 5 fecha · 6 fecha y hora · 7 total texto · 8 total entero · 9 total moneda · 10 porcentaje · 11 total porcentaje
            Parte("xl/styles.xml",
                """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><numFmts count="4"><numFmt numFmtId="164" formatCode="&quot;₡&quot;#,##0.00"/><numFmt numFmtId="165" formatCode="dd/mm/yyyy"/><numFmt numFmtId="166" formatCode="dd/mm/yyyy hh:mm"/><numFmt numFmtId="167" formatCode="0.00&quot; %&quot;"/></numFmts><fonts count="4"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="14"/><name val="Calibri"/></font><font><b/><sz val="11"/><color rgb="FFFFFFFF"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts><fills count="4"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill><fill><patternFill patternType="solid"><fgColor rgb="FF2E7D32"/></patternFill></fill><fill><patternFill patternType="solid"><fgColor rgb="FFE8F5E9"/></patternFill></fill></fills><borders count="1"><border/></borders><cellStyleXfs count="1"><xf/></cellStyleXfs><cellXfs count="12"><xf/><xf fontId="1" applyFont="1"/><xf fontId="2" fillId="2" applyFont="1" applyFill="1"/><xf numFmtId="3" applyNumberFormat="1"/><xf numFmtId="164" applyNumberFormat="1"/><xf numFmtId="165" applyNumberFormat="1"/><xf numFmtId="166" applyNumberFormat="1"/><xf fontId="3" fillId="3" applyFont="1" applyFill="1"/><xf numFmtId="3" fontId="3" fillId="3" applyNumberFormat="1" applyFont="1" applyFill="1"/><xf numFmtId="164" fontId="3" fillId="3" applyNumberFormat="1" applyFont="1" applyFill="1"/><xf numFmtId="167" applyNumberFormat="1"/><xf numFmtId="167" fontId="3" fillId="3" applyNumberFormat="1" applyFont="1" applyFill="1"/></cellXfs></styleSheet>""");

            var hoja = new StringBuilder();
            hoja.Append("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">""");
            var filaEncabezado = Encabezado(vm).Count() + 2;
            hoja.Append($"""<sheetViews><sheetView workbookViewId="0"><pane ySplit="{filaEncabezado}" topLeftCell="A{filaEncabezado + 1}" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>""");
            hoja.Append("<cols>");
            for (var c = 0; c < vm.Columnas.Count; c++)
            {
                var ancho = Math.Clamp(Math.Max(vm.Columnas[c].Titulo.Length,
                    vm.Filas.Select(f => ReporteVM.Formatear(f[c], vm.Columnas[c].Tipo).Length).DefaultIfEmpty(0).Max()) + 3, 10, 60);
                hoja.Append($"""<col min="{c + 1}" max="{c + 1}" width="{ancho}" customWidth="1"/>""");
            }
            hoja.Append("</cols><sheetData>");

            var r = 0;
            var primera = true;
            foreach (var l in Encabezado(vm))
            {
                r++;
                hoja.Append($"<row r=\"{r}\">").Append(Texto("A", r, l, primera ? 1 : 0)).Append("</row>");
                primera = false;
            }
            r += 2;
            hoja.Append($"<row r=\"{r}\">");
            for (var c = 0; c < vm.Columnas.Count; c++) hoja.Append(Texto(Col(c), r, vm.Columnas[c].Titulo, 2));
            hoja.Append("</row>");
            foreach (var fila in vm.Filas) Fila(fila, false);
            if (vm.Totales is not null) Fila(vm.Totales, true);
            hoja.Append("</sheetData>");
            if (vm.Columnas.Count > 0)
                hoja.Append($"""<autoFilter ref="A{filaEncabezado}:{Col(vm.Columnas.Count - 1)}{Math.Max(filaEncabezado, filaEncabezado + vm.Filas.Count)}"/>""");
            hoja.Append("</worksheet>");
            Parte("xl/worksheets/sheet1.xml", hoja.ToString());

            void Fila(object?[] fila, bool total)
            {
                r++;
                hoja.Append($"<row r=\"{r}\">");
                for (var c = 0; c < vm.Columnas.Count; c++)
                {
                    var celda = Col(c) + r;
                    var tipo = vm.Columnas[c].Tipo;
                    switch (fila[c])
                    {
                        case null:
                            if (total) hoja.Append($"<c r=\"{celda}\" s=\"7\"/>");
                            break;
                        case DateTime d:
                            hoja.Append(Numero(celda, d.ToOADate(), tipo == TipoColumna.Fecha ? 5 : 6));
                            break;
                        case DateOnly d:
                            hoja.Append(Numero(celda, d.ToDateTime(TimeOnly.MinValue).ToOADate(), 5));
                            break;
                        case int or decimal or double:
                            var estilo = tipo switch
                            {
                                TipoColumna.Moneda => total ? 9 : 4,
                                TipoColumna.Porcentaje => total ? 11 : 10,
                                _ => total ? 8 : 3
                            };
                            hoja.Append(Numero(celda, Convert.ToDouble(fila[c], CultureInfo.InvariantCulture), estilo));
                            break;
                        default:
                            hoja.Append(Texto(Col(c), r, fila[c]!.ToString()!, total ? 7 : 0));
                            break;
                    }
                }
                hoja.Append("</row>");
            }
        }
        return ms.ToArray();

        static string Texto(string col, int fila, string valor, int estilo) =>
            $"<c r=\"{col}{fila}\" t=\"inlineStr\"{(estilo > 0 ? $" s=\"{estilo}\"" : "")}><is><t xml:space=\"preserve\">{SecurityElement.Escape(valor)}</t></is></c>";
        static string Numero(string celda, double valor, int estilo) =>
            $"<c r=\"{celda}\" s=\"{estilo}\"><v>{valor.ToString("R", CultureInfo.InvariantCulture)}</v></c>";
        static string Col(int i)
        {
            var s = "";
            for (i++; i > 0; i = (i - 1) / 26) s = (char)('A' + (i - 1) % 26) + s;
            return s;
        }
    }

    // ───────────────────────── PDF ─────────────────────────

    private const float AnchoPagina = 842, AltoPagina = 595, Margen = 36, AltoFila = 15, TamFuente = 8;

    /// <summary>PDF 1.4 horizontal (A4) con Helvetica. Repite el encabezado de la tabla en cada página y numera las páginas.</summary>
    public static byte[] Pdf(ReporteVM vm)
    {
        var cols = vm.Columnas;
        var util = AnchoPagina - 2 * Margen;
        var celdas = vm.Filas.Select(f => f.Select((v, i) => Limpiar(ReporteVM.Formatear(v, cols[i].Tipo))).ToArray()).ToList();
        string[]? totales = vm.Totales?.Select((v, i) => Limpiar(ReporteVM.Formatear(v, cols[i].Tipo))).ToArray();

        // Ancho de columnas proporcional al contenido más largo, con mínimo y máximo.
        var anchos = cols.Select((c, i) =>
        {
            var max = Math.Max(Ancho(Limpiar(c.Titulo), true), celdas.Select(f => Ancho(f[i], false)).DefaultIfEmpty(0).Max());
            if (totales is not null) max = Math.Max(max, Ancho(totales[i], true));
            return Math.Clamp(max + 10, 40, 260);
        }).ToArray();
        var suma = anchos.Sum();
        if (suma > 0) anchos = anchos.Select(a => a * util / suma).ToArray();

        var paginas = new List<StringBuilder>();
        StringBuilder pag = null!;
        float y = 0;
        var encabezado = Encabezado(vm).Select(Limpiar).ToList();

        void NuevaPagina()
        {
            pag = new StringBuilder();
            paginas.Add(pag);
            y = AltoPagina - Margen;
            if (paginas.Count == 1)
            {
                Escribir(pag, Margen, y - 14, encabezado[0], 15, true, "0.18 0.49 0.20");
                y -= 24;
                foreach (var l in encabezado.Skip(1)) { Escribir(pag, Margen, y - 9, l, 9, false, "0.25 0.25 0.25"); y -= 13; }
                y -= 6;
            }
            else
            {
                Escribir(pag, Margen, y - 9, encabezado[0], 9, true, "0.18 0.49 0.20");
                y -= 18;
            }
            // Encabezado de la tabla
            pag.Append($"0.18 0.49 0.20 rg {F(Margen)} {F(y - AltoFila)} {F(util)} {F(AltoFila)} re f\n");
            FilaPdf(cols.Select(c => Limpiar(c.Titulo)).ToArray(), true, "1 1 1");
            pag.Append("0.6 0.6 0.6 RG 0.5 w\n");
        }

        void FilaPdf(string[] valores, bool negrita, string color)
        {
            var x = Margen;
            for (var i = 0; i < cols.Count; i++)
            {
                var texto = Recortar(valores[i], anchos[i] - 8, negrita);
                var tx = cols[i].Numerica ? x + anchos[i] - 4 - Ancho(texto, negrita) : x + 4;
                Escribir(pag, tx, y - AltoFila + 4.5f, texto, TamFuente, negrita, color);
                x += anchos[i];
            }
            y -= AltoFila;
        }

        NuevaPagina();
        if (celdas.Count == 0)
        {
            Escribir(pag, Margen + 4, y - 14, Limpiar(vm.MensajeVacio), 9, false, "0.4 0.4 0.4");
        }
        for (var n = 0; n < celdas.Count; n++)
        {
            if (y - AltoFila < Margen + 20) NuevaPagina();
            if (n % 2 == 1) pag.Append($"0.96 0.97 0.96 rg {F(Margen)} {F(y - AltoFila)} {F(util)} {F(AltoFila)} re f\n");
            FilaPdf(celdas[n], false, "0.1 0.1 0.1");
            pag.Append($"{F(Margen)} {F(y)} m {F(Margen + util)} {F(y)} l S\n");
        }
        if (totales is not null)
        {
            if (y - AltoFila < Margen + 20) NuevaPagina();
            pag.Append($"0.91 0.96 0.91 rg {F(Margen)} {F(y - AltoFila)} {F(util)} {F(AltoFila)} re f\n");
            FilaPdf(totales, true, "0.1 0.1 0.1");
        }
        if (vm.Resumen.Count > 0)
        {
            y -= 10;
            foreach (var (etiqueta, valor) in vm.Resumen)
            {
                if (y - 13 < Margen + 20) NuevaPagina();
                Escribir(pag, Margen, y - 10, Limpiar(etiqueta + ": "), 9, true, "0.2 0.2 0.2");
                Escribir(pag, Margen + Ancho(Limpiar(etiqueta + ": "), true) * 9 / TamFuente + 2, y - 10, Limpiar(valor), 9, false, "0.2 0.2 0.2");
                y -= 13;
            }
        }

        for (var i = 0; i < paginas.Count; i++)
        {
            var pie = Limpiar($"Cfarm · Sistema Integral de Gestión · Página {i + 1} de {paginas.Count}");
            Escribir(paginas[i], Margen, Margen - 14, pie, 7.5f, false, "0.45 0.45 0.45");
        }

        // Ensamblado: 1 catálogo, 2 páginas, 3 Helvetica, 4 Helvetica-Bold, luego página + contenido por cada hoja.
        var latin1 = Encoding.Latin1;
        using var ms = new MemoryStream();
        var offsets = new List<long>();
        void Raw(string s) { var b = latin1.GetBytes(s); ms.Write(b); }
        void Objeto(string cuerpo) { offsets.Add(ms.Position); Raw($"{offsets.Count} 0 obj\n{cuerpo}\nendobj\n"); }

        Raw("%PDF-1.4\n%âãÏÓ\n");
        Objeto("<< /Type /Catalog /Pages 2 0 R >>");
        var kids = string.Join(' ', Enumerable.Range(0, paginas.Count).Select(i => $"{5 + i * 2} 0 R"));
        Objeto($"<< /Type /Pages /Kids [{kids}] /Count {paginas.Count} >>");
        Objeto("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        Objeto("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");
        foreach (var p in paginas)
        {
            var contenido = p.ToString();
            Objeto($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(AnchoPagina)} {F(AltoPagina)}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {offsets.Count + 2} 0 R >>");
            Objeto($"<< /Length {latin1.GetByteCount(contenido)} >>\nstream\n{contenido}\nendstream");
        }
        var xref = ms.Position;
        Raw($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
        foreach (var o in offsets) Raw($"{o:D10} 00000 n \n");
        Raw($"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R /Info << /Title ({Escapar(Limpiar(vm.Definicion.Titulo))}) /Producer (Cfarm) >> >>\nstartxref\n{xref}\n%%EOF\n");
        return ms.ToArray();
    }

    private static void Escribir(StringBuilder sb, float x, float y, string texto, float tam, bool negrita, string color) =>
        sb.Append($"BT {color} rg /{(negrita ? "F2" : "F1")} {F(tam)} Tf {F(x)} {F(y)} Td ({Escapar(texto)}) Tj ET\n");

    private static string F(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    private static string Escapar(string s) => s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");

    /// <summary>Convierte el texto a caracteres que existen en WinAnsiEncoding (₡ → ¢, rayas, espacios finos).</summary>
    private static string Limpiar(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            sb.Append(ch switch
            {
                '₡' => '¢',
                '—' => '\u0097',
                '–' => '\u0096',
                '−' => '-',
                '…' => '\u0085',
                '‘' => '\u0091', '’' => '\u0092', '“' => '\u0093', '”' => '\u0094',
                '•' => '\u0095',
                ' ' or ' ' or ' ' => ' ',
                _ when ch < 256 => ch,
                _ => '?'
            });
        }
        return sb.ToString();
    }

    /// <summary>Ancho aproximado del texto en puntos (Helvetica, tamaño de la tabla).</summary>
    private static float Ancho(string s, bool negrita)
    {
        float total = 0;
        foreach (var ch in s)
        {
            total += ch switch
            {
                >= '0' and <= '9' or '¢' or '$' or '#' or '_' => 556,
                ' ' or '.' or ',' or ':' or ';' or '!' or 'i' or 'l' or 'j' or '\'' or '|' => 278,
                'f' or 't' or 'r' or 'I' or '(' or ')' or '-' or '/' => 333,
                'm' or 'M' => 833,
                'w' or 'W' => 778,
                '%' => 889,
                >= 'A' and <= 'Z' => 680,
                'Á' or 'É' or 'Í' or 'Ó' or 'Ú' or 'Ñ' => 680,
                _ => 540
            };
        }
        return total * TamFuente / 1000f * (negrita ? 1.06f : 1f);
    }

    private static string Recortar(string s, float max, bool negrita)
    {
        if (Ancho(s, negrita) <= max) return s;
        while (s.Length > 1 && Ancho(s + "\u0085", negrita) > max) s = s[..^1];
        return s.TrimEnd() + "\u0085";
    }
}
