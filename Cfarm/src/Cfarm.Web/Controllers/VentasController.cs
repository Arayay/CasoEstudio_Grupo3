using System.Text.Json;
using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 4 · Ventas, punto de venta, pedidos y reservas (VEN-001 a VEN-012).</summary>
[Authorize(Roles = Acceso.Ventas)]
public class VentasController(DatosDemo datos) : Controller
{
    public IActionResult Index(string? canal = null)
    {
        var ventas = datos.Ventas.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(canal)) ventas = ventas.Where(v => v.Canal == canal);
        ViewBag.Canal = canal;
        ViewBag.Canales = datos.Ventas.Select(v => v.Canal).Distinct().Order().ToList();
        return View(ventas.OrderByDescending(v => v.Fecha).ToList());
    }

    [HttpGet]
    public IActionResult PuntoDeVenta()
    {
        var disponibles = datos.ConsultarExistencias()
            .GroupBy(e => e.Producto)
            .Select(g => new ProductoPosVM(g.Key.Id, g.Key.Codigo, g.Key.Nombre, g.Key.Categoria, g.Key.PrecioDetalle,
                g.Sum(x => x.Existencia.Disponible)))
            .ToList();
        var clientes = datos.Clientes.Where(c => c.Activo)
            .Select(c => new ClientePosVM(c.Id, c.Nombre, c.Tipo, c.DescuentoLista))
            .ToList();
        return View(new PuntoDeVentaVM(disponibles, clientes));
    }

    public record LineaVenta(int Id, int Cantidad);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult PuntoDeVenta(string? lineas, int? clienteId, string? metodoPago)
    {
        List<LineaVenta>? detalle = null;
        try
        {
            detalle = string.IsNullOrWhiteSpace(lineas)
                ? null
                : JsonSerializer.Deserialize<List<LineaVenta>>(lineas, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        }
        catch (JsonException) { }

        if (detalle is null || detalle.Count == 0 || detalle.Any(l => l.Cantidad <= 0))
        {
            TempData["Error"] = "Agregue al menos un producto con cantidad mayor que cero.";
            return RedirectToAction(nameof(PuntoDeVenta));
        }
        if (string.IsNullOrWhiteSpace(metodoPago))
        {
            TempData["Error"] = "Seleccione el método de pago.";
            return RedirectToAction(nameof(PuntoDeVenta));
        }

        var numero = $"V-{datos.Ventas.Max(v => v.Id) + 1:000000}";
        TempData["Exito"] = $"Venta {numero} registrada ({detalle.Sum(l => l.Cantidad)} unidades, {metodoPago}).";
        return RedirectToAction(nameof(PuntoDeVenta));
    }

    public IActionResult Pedidos(string? estado = null)
    {
        var pedidos = datos.Pedidos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(estado)) pedidos = pedidos.Where(p => p.Estado == estado);
        ViewBag.Estado = estado;
        return View(pedidos.OrderByDescending(p => p.Fecha).ToList());
    }
}
