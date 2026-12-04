using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 8 · Reportes, indicadores y consultas (REP-001 a REP-005 y reportes complementarios).</summary>
public class ReportesController(DatosDemo datos, CatalogoReportes catalogo, SesionActual sesion) : Controller
{
    /// <summary>Tablero de indicadores de ventas (REP-002) con el catálogo de reportes.</summary>
    [TienePermiso(Permisos.RepIndicadores)]
    public IActionResult Index(DateTime? desde = null, DateTime? hasta = null)
    {
        var d = DateOnly.FromDateTime(desde ?? DateTime.Today.AddDays(-30));
        var h = DateOnly.FromDateTime(hasta ?? DateTime.Today);
        var ventas = datos.Ventas
            .Where(v => v.Estado == "Confirmada")
            .Where(v => DateOnly.FromDateTime(v.Fecha) >= d && DateOnly.FromDateTime(v.Fecha) <= h)
            .ToList();
        var importe = ventas.Sum(v => v.Total);

        var vm = new ReportesVM(d, h, ventas.Count, importe,
            ventas.Count == 0 ? 0 : Math.Round(importe / ventas.Count, 2),
            ventas.GroupBy(v => v.Vendedor).Select(g => new FilaReporte(g.Key, g.Count(), g.Sum(v => v.Total)))
                .OrderByDescending(f => f.Importe).ToList(),
            ventas.GroupBy(v => v.Canal).Select(g => new FilaReporte(g.Key, g.Count(), g.Sum(v => v.Total)))
                .OrderByDescending(f => f.Importe).ToList());
        ViewBag.Catalogo = Permitidos();
        return View(vm);
    }

    /// <summary>Catálogo con los reportes que el rol puede abrir.</summary>
    [TienePermiso(Permisos.RepConsultas, Permisos.RepIndicadores, Permisos.RepMovimientos, Permisos.RepSeguimiento)]
    public IActionResult Catalogo() => View(Permitidos());

    /// <summary>Abre un reporte del catálogo con sus filtros. Al abrirlo por primera vez usa filtros por defecto.</summary>
    [Authorize]
    public IActionResult Ver(string id)
    {
        if (CatalogoReportes.Buscar(id) is not { } def) return NotFound();
        if (!CatalogoReportes.PuedeVer(def, sesion)) return Forbid();
        var vm = catalogo.Generar(def, Request.Query, sesion);
        ViewBag.Consulta = Consulta(vm);
        return View(vm);
    }

    /// <summary>Exporta el reporte con los mismos filtros a PDF, XLSX o CSV. No modifica datos.</summary>
    [Authorize]
    public IActionResult Exportar(string id, string? formato)
    {
        if (CatalogoReportes.Buscar(id) is not { } def) return NotFound();
        if (!CatalogoReportes.PuedeVer(def, sesion)) return Forbid();
        var vm = catalogo.Generar(def, Request.Query, sesion);
        var consulta = Consulta(vm);
        if (!vm.Valido)
        {
            TempData["Error"] = "Corrija los filtros antes de exportar: " + string.Join(" ", vm.Errores);
            return Redirect(Url.Action(nameof(Ver), new { id = def.Clave }) + consulta);
        }
        if (vm.Filas.Count == 0)
        {
            TempData["Error"] = "No hay datos para exportar con los filtros seleccionados.";
            return Redirect(Url.Action(nameof(Ver), new { id = def.Clave }) + consulta);
        }
        if (ExportadorReportes.Exportar(vm, formato) is not { } archivo)
        {
            TempData["Error"] = "Seleccione un formato de exportación válido: PDF, Excel (XLSX) o CSV.";
            return Redirect(Url.Action(nameof(Ver), new { id = def.Clave }) + consulta);
        }
        return File(archivo.Contenido, archivo.TipoMime, archivo.Nombre);
    }

    /// <summary>REP-003: acceso directo desde el menú.</summary>
    [TienePermiso(Permisos.RepMovimientos)]
    public IActionResult Movimientos(int? productoId = null) =>
        productoId is null
            ? RedirectToAction(nameof(Ver), new { id = "movimientos" })
            : RedirectToAction(nameof(Ver), new { id = "movimientos", producto = productoId.ToString() });

    /// <summary>REP-005: acceso directo desde el menú.</summary>
    [TienePermiso(Permisos.RepSeguimiento)]
    public IActionResult Seguimiento() => RedirectToAction(nameof(Ver), new { id = "seguimiento" });

    private List<DefinicionReporte> Permitidos() =>
        CatalogoReportes.Definiciones.Where(d => CatalogoReportes.PuedeVer(d, sesion)).ToList();

    /// <summary>Cadena de consulta con los filtros efectivos, para exportar exactamente lo que se ve.</summary>
    private static string Consulta(ReporteVM vm) =>
        QueryString.Create(vm.Filtros.Select(f => new KeyValuePair<string, string?>(f.Nombre, f.Valor ?? ""))).Value ?? "";
}
