using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 8 · Reportes, indicadores y consultas (REP-001 a REP-005).</summary>
[Authorize(Roles = Acceso.Reportes)]
public class ReportesController(DatosDemo datos) : Controller
{
    /// <summary>REP-001 y REP-002.</summary>
    [Authorize(Roles = Acceso.SoloAdmin)]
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
        return View(vm);
    }

    /// <summary>REP-003: movimientos de un producto.</summary>
    public IActionResult Movimientos(int? productoId = null)
    {
        var productos = datos.Productos.Where(p => p.Activo).OrderBy(p => p.Codigo).ToList();
        var id = productoId ?? productos.First().Id;
        var movimientos = datos.Movimientos.Where(m => m.ProductoId == id).OrderByDescending(m => m.Fecha).ToList();
        return View(new MovimientosVM(productos, id, movimientos));
    }
}
