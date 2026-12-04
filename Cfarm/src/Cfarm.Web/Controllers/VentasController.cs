using System.Text.Json;
using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 4 · Ventas, punto de venta, pedidos y reservas (VEN-001 a VEN-013).</summary>
public class VentasController(DatosDemo datos, SesionActual sesion) : Controller
{
    public static readonly string[] MetodosPago = ["Efectivo", "Tarjeta", "SINPE Móvil", "Transferencia", "Crédito"];
    public static readonly string[] Origenes = ["Teléfono", "Tienda física", "Vendedor en ruta", "Mi Pyme Store", "Odoo"];

    [TienePermiso(Permisos.VenConsultar)]
    public IActionResult Index(string? canal = null)
    {
        var ventas = datos.Ventas.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(canal)) ventas = ventas.Where(v => v.Canal == canal);
        ViewBag.Canal = canal;
        ViewBag.Canales = datos.Ventas.Select(v => v.Canal).Distinct().Order().ToList();
        return View(ventas.OrderByDescending(v => v.Fecha).ToList());
    }

    [TienePermiso(Permisos.VenConsultar)]
    public IActionResult Detalle(int id)
    {
        var v = datos.Ventas.FirstOrDefault(x => x.Id == id);
        if (v is null) return NotFound();
        var lineas = datos.DetalleVentas.GetValueOrDefault(id) ?? [];
        List<KeyValuePair<string, string>> campos =
        [
            new("Fecha", Fmt.FechaHora(v.Fecha)), new("Cliente", v.Cliente), new("Vendedor", v.Vendedor), new("Canal", v.Canal),
            new("Método de pago", v.MetodoPago), new("Total", Fmt.Crc(v.Total)), new("Estado", v.Estado)
        ];
        if (v.MontoRecibido is decimal r) campos.Add(new("Monto recibido", Fmt.Crc(r)));
        if (v.Vuelto is decimal vu) campos.Add(new("Vuelto", Fmt.Crc(vu)));
        if (v.MotivoAnulacion is not null) campos.Add(new("Motivo de anulación", v.MotivoAnulacion));

        return View("Detalle", new DetalleVM($"Venta {v.Numero}", "Ventas y pedidos", "Volver a ventas", Url.Action(nameof(Index))!, campos,
            "Productos", ["Producto", "#Cantidad", "#Precio", "#Importe"],
            lineas.Select(l => new[] { l.Producto, l.Cantidad.ToString(), Fmt.Crc(l.Precio), Fmt.Crc(l.Importe) }).ToList(),
            "_AccionesVenta", v));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPuntoVenta)]
    public IActionResult Confirmar(int id)
    {
        var error = datos.ConfirmarVenta(id, sesion.Usuario!);
        if (error is null) TempData["Exito"] = "Venta confirmada.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenAnular)]
    public IActionResult Anular(int id, string? motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length < 5)
        {
            TempData["Error"] = "Indique el motivo de la anulación (mínimo 5 caracteres).";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        var error = datos.AnularVenta(id, motivo, sesion.Usuario!);
        if (error is null) TempData["Exito"] = "Venta anulada. El cambio quedó registrado en la bitácora.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Detalle), new { id });
    }

    // ---------- Punto de venta (VEN-013: cobro y vuelto) ----------

    [HttpGet, TienePermiso(Permisos.VenPuntoVenta)]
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

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPuntoVenta)]
    public IActionResult PuntoDeVenta(string? lineas, int? clienteId, string? metodoPago, decimal? montoRecibido)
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
        if (string.IsNullOrWhiteSpace(metodoPago) || !MetodosPago.Contains(metodoPago))
        {
            TempData["Error"] = "Seleccione el método de pago.";
            return RedirectToAction(nameof(PuntoDeVenta));
        }

        var (venta, error) = datos.RegistrarVenta(detalle.Select(l => (l.Id, l.Cantidad)).ToList(), clienteId, metodoPago, montoRecibido, sesion.Usuario!);
        if (venta is null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(PuntoDeVenta));
        }

        TempData["Exito"] = venta.Vuelto is decimal vuelto
            ? $"Venta cobrada con éxito. {venta.Numero}: total {Fmt.Crc(venta.Total)}, recibido {Fmt.Crc(venta.MontoRecibido!.Value)}. Entregue un vuelto de {Fmt.Crc(vuelto)}."
            : $"Venta cobrada con éxito. {venta.Numero}: total {Fmt.Crc(venta.Total)} ({venta.MetodoPago}).";
        return RedirectToAction(nameof(PuntoDeVenta));
    }

    // ---------- Pedidos ----------

    [TienePermiso(Permisos.VenPedidos)]
    public IActionResult Pedidos(string? estado = null)
    {
        var pedidos = datos.Pedidos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(estado)) pedidos = pedidos.Where(p => p.Estado == estado);
        ViewBag.Estado = estado;
        return View(pedidos.OrderByDescending(p => p.Fecha).ToList());
    }

    [HttpGet, TienePermiso(Permisos.VenPedidos)]
    public IActionResult NuevoPedido()
    {
        CargarListasPedido();
        return View(new PedidoForm { FechaAcordada = DateTime.Today.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPedidos)]
    public IActionResult NuevoPedido(PedidoForm form)
    {
        if (!Origenes.Contains(form.Origen)) ModelState.AddModelError(nameof(form.Origen), "Seleccione un origen válido");
        if (form.TipoEntrega is not ("Retiro" or "Domicilio")) ModelState.AddModelError(nameof(form.TipoEntrega), "Seleccione el tipo de entrega");
        if (form.TipoEntrega == "Domicilio" && string.IsNullOrWhiteSpace(form.Direccion))
            ModelState.AddModelError(nameof(form.Direccion), "Indique la dirección de entrega");
        if (form.FechaAcordada < DateTime.Today) ModelState.AddModelError(nameof(form.FechaAcordada), "La fecha no puede ser anterior a hoy");

        var lineas = new List<(int, int)>();
        for (var i = 0; i < form.Lineas.Count; i++)
        {
            var l = form.Lineas[i];
            if (l.ProductoId is null && l.Cantidad is null) continue;
            if (l.ProductoId is null || l.Cantidad is not > 0) ModelState.AddModelError($"Lineas[{i}].ProductoId", "Complete producto y cantidad");
            else lineas.Add((l.ProductoId.Value, l.Cantidad.Value));
        }
        if (lineas.Count == 0 && ModelState.IsValid) ModelState.AddModelError(string.Empty, "Agregue al menos un producto al pedido.");

        if (ModelState.IsValid)
        {
            var (pedido, error) = datos.RegistrarPedido(form, lineas, sesion.Usuario!);
            if (pedido is not null)
            {
                TempData["Exito"] = $"Pedido {pedido.Numero} registrado por {Fmt.Crc(pedido.Total)}. Las unidades quedaron reservadas.";
                return RedirectToAction(nameof(Pedidos));
            }
            ModelState.AddModelError(string.Empty, error!);
        }
        CargarListasPedido();
        return View(form);
    }

    [TienePermiso(Permisos.VenPedidos)]
    public IActionResult DetallePedido(int id)
    {
        var p = datos.Pedidos.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();
        var lineas = datos.DetallePedidos.GetValueOrDefault(id) ?? [];
        return View("Detalle", new DetalleVM($"Pedido {p.Numero}", "Ventas y pedidos", "Volver a pedidos", Url.Action(nameof(Pedidos))!,
        [
            new("Fecha", Fmt.FechaHora(p.Fecha)), new("Cliente", p.Cliente), new("Origen", p.Origen), new("Tipo de entrega", p.TipoEntrega),
            new("Fecha acordada", Fmt.Fecha(p.FechaAcordada)), new("Dirección", p.Direccion ?? "—"), new("Total", Fmt.Crc(p.Total)),
            new("Estado", p.Estado), new("Observaciones", p.Observaciones ?? "—")
        ],
        "Productos reservados", ["Producto", "#Cantidad", "#Precio", "#Importe"],
        lineas.Select(l => new[] { l.Producto, l.Cantidad.ToString(), Fmt.Crc(l.Precio), Fmt.Crc(l.Importe) }).ToList(),
        "_AccionesPedido", p));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPedidos)]
    public IActionResult AvanzarPedido(int id) => Resultado(datos.AvanzarPedido(id, sesion.Usuario!), "Estado del pedido actualizado.", id);

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPedidos)]
    public IActionResult RegistrarRetiro(int id) => Resultado(datos.RegistrarRetiro(id, sesion.Usuario!), "Retiro registrado. El pedido quedó completado y se descontaron las existencias.", null);

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.VenPedidos)]
    public IActionResult CancelarPedido(int id) => Resultado(datos.CancelarPedido(id, sesion.Usuario!), "Pedido cancelado. Las reservas se liberaron.", id);

    private IActionResult Resultado(string? error, string exito, int? volverA)
    {
        if (error is null) TempData["Exito"] = exito;
        else TempData["Error"] = error;
        return volverA is int id ? RedirectToAction(nameof(DetallePedido), new { id }) : RedirectToAction(nameof(Pedidos));
    }

    private void CargarListasPedido()
    {
        ViewBag.Clientes = datos.Clientes.Where(c => c.Activo).OrderBy(c => c.Nombre).ToList();
        ViewBag.Productos = datos.ConsultarExistencias().GroupBy(e => e.Producto)
            .Select(g => new ProductoPosVM(g.Key.Id, g.Key.Codigo, g.Key.Nombre, g.Key.Categoria, g.Key.PrecioDetalle, g.Sum(x => x.Existencia.Disponible)))
            .Where(p => p.Disponible > 0).ToList();
    }
}
