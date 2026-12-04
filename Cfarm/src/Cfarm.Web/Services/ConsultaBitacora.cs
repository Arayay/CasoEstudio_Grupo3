using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

/// <summary>PRO-019, INV-029 y bitácora de seguridad: filtros, validación del período y paginación.</summary>
public static class ConsultaBitacora
{
    public const int TamanoPagina = 10;

    public static BitacoraVM Armar(DatosDemo datos, string modulo, FiltroBitacora f, string titulo, string migas)
    {
        f.Hasta ??= DateTime.Today;
        f.Desde ??= f.Hasta.Value.AddDays(-30);
        var delModulo = datos.Bitacora.Where(b => b.Modulo == modulo).ToList();

        string? error = null;
        if (f.Desde > f.Hasta) error = "La fecha inicial no puede ser posterior a la fecha final.";
        else if ((f.Hasta.Value - f.Desde.Value).TotalDays > 366) error = "El período no puede ser mayor a un año.";

        var consulta = error is not null ? [] : delModulo
            .Where(b => b.FechaHora.Date >= f.Desde.Value.Date && b.FechaHora.Date <= f.Hasta.Value.Date)
            .Where(b => f.UsuarioId is null || b.UsuarioId == f.UsuarioId)
            .Where(b => string.IsNullOrWhiteSpace(f.Accion) || b.Accion == f.Accion)
            .Where(b => string.IsNullOrWhiteSpace(f.Tabla) || b.Tabla == f.Tabla)
            .Where(b => string.IsNullOrWhiteSpace(f.IdRegistro) || b.IdRegistro.Contains(f.IdRegistro.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(b => b.FechaHora).ThenByDescending(b => b.Id)
            .ToList();

        var paginas = Math.Max(1, (int)Math.Ceiling(consulta.Count / (double)TamanoPagina));
        f.Pagina = Math.Clamp(f.Pagina, 1, paginas);
        var pagina = consulta.Skip((f.Pagina - 1) * TamanoPagina).Take(TamanoPagina).ToList();

        var ids = delModulo.Select(b => b.UsuarioId).Distinct().ToHashSet();
        return new BitacoraVM(titulo, migas, modulo, f, pagina, consulta.Count, paginas,
            datos.Usuarios.Where(u => ids.Contains(u.Id)).OrderBy(u => u.NombreUsuario).ToList(),
            delModulo.Select(b => b.Accion).Distinct().Order().ToList(),
            delModulo.Select(b => b.Tabla).Distinct().Order().ToList(),
            error);
    }
}
