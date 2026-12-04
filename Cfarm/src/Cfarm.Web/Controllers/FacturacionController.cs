using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 6 · Facturación electrónica, pagos, crédito y comisiones (FAE-001 a FAE-007).</summary>
public class FacturacionController(DatosDemo datos, SesionActual sesion) : Controller
{
    public static readonly string[] MetodosPago = ["Efectivo", "Tarjeta", "SINPE Móvil", "Transferencia"];

    [TienePermiso(Permisos.FacFacturas)]
    public IActionResult Index() => View(datos.Facturas.OrderByDescending(f => f.Fecha).ToList());

    [TienePermiso(Permisos.FacFacturas, Permisos.FacCobros)]
    public IActionResult Comprobante(int id)
    {
        var f = datos.Facturas.FirstOrDefault(x => x.Id == id);
        if (f is null) return NotFound();
        var pagos = datos.Pagos.Where(p => p.FacturaId == id).OrderBy(p => p.Fecha).ToList();
        var volver = sesion.Puede(Permisos.FacFacturas) ? Url.Action(nameof(Index))! : Url.Action(nameof(CuentasPorCobrar))!;
        return View("Detalle", new DetalleVM($"Factura {f.Consecutivo[^10..]}", "Facturación y pagos", "Volver", volver,
        [
            new("Consecutivo", f.Consecutivo), new("Fecha de emisión", Fmt.FechaHora(f.Fecha)), new("Cliente", f.Cliente),
            new("Condición", f.Condicion), new("Vencimiento", f.Vencimiento is DateOnly v ? Fmt.Fecha(v) : "—"),
            new("Total", Fmt.Crc(f.Total)), new("Saldo", Fmt.Crc(f.Saldo)), new("Estado en Hacienda", f.EstadoHacienda), new("Pago", f.EstadoPago)
        ],
        "Pagos recibidos", ["Fecha", "Método", "Referencia", "Registró", "#Monto"],
        pagos.Select(p => new[] { Fmt.FechaHora(p.Fecha), p.Metodo, p.Referencia ?? "—", p.Usuario, Fmt.Crc(p.Monto) }).ToList()));
    }

    // ---------- Generar factura ----------

    [HttpGet, TienePermiso(Permisos.FacFacturas)]
    public IActionResult Generar()
    {
        ViewBag.Ventas = datos.VentasSinFactura();
        return View(new FacturaForm());
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.FacFacturas)]
    public IActionResult Generar(FacturaForm form)
    {
        if (ModelState.IsValid)
        {
            var (factura, error) = datos.GenerarFactura(form.VentaId!.Value, sesion.Usuario!);
            if (factura is not null)
            {
                TempData["Exito"] = $"Factura {factura.Consecutivo} generada y aceptada por Hacienda (simulado).";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(nameof(form.VentaId), error!);
        }
        ViewBag.Ventas = datos.VentasSinFactura();
        return View(form);
    }

    // ---------- Registrar pago ----------

    [HttpGet, TienePermiso(Permisos.FacFacturas, Permisos.FacCobros)]
    public IActionResult RegistrarPago(int? facturaId = null)
    {
        ViewBag.Facturas = FacturasConSaldo();
        var f = datos.Facturas.FirstOrDefault(x => x.Id == facturaId);
        return View(new PagoForm { FacturaId = facturaId, Monto = f?.Saldo });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.FacFacturas, Permisos.FacCobros)]
    public IActionResult RegistrarPago(PagoForm form)
    {
        if (!string.IsNullOrEmpty(form.Metodo) && !MetodosPago.Contains(form.Metodo))
            ModelState.AddModelError(nameof(form.Metodo), "Seleccione un método válido");
        if (ModelState.IsValid && datos.RegistrarPago(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(nameof(form.Monto), error);
        if (!ModelState.IsValid)
        {
            ViewBag.Facturas = FacturasConSaldo();
            return View(form);
        }
        TempData["Exito"] = $"Pago de {Fmt.Crc(form.Monto!.Value)} registrado.";
        return RedirectToAction(nameof(Comprobante), new { id = form.FacturaId });
    }

    private List<Factura> FacturasConSaldo() => datos.Facturas.Where(f => f.Saldo > 0 && f.EstadoHacienda != "Rechazada").OrderBy(f => f.Cliente).ToList();

    // ---------- Cuentas por cobrar y comisiones ----------

    [TienePermiso(Permisos.FacCobros)]
    public IActionResult CuentasPorCobrar() =>
        View(datos.Facturas.Where(f => f.Saldo > 0 && f.Condicion == "Crédito").OrderBy(f => f.Vencimiento).ToList());

    [TienePermiso(Permisos.FacComisiones)]
    public IActionResult Comisiones() => View(datos.Comisiones);

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.FacComisiones)]
    public IActionResult Liquidar(string vendedor, string periodo)
    {
        var error = datos.LiquidarComision(vendedor, periodo, sesion.Usuario!);
        if (error is null) TempData["Exito"] = $"Comisión de {vendedor} ({periodo}) liquidada.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Comisiones));
    }

    [HttpGet, TienePermiso(Permisos.FacReglasComision)]
    public IActionResult ReglasComision() =>
        View(datos.Comisiones.GroupBy(c => c.Vendedor)
            .Select(g => new ReglaComisionItem { Vendedor = g.Key, Porcentaje = g.OrderByDescending(c => c.Estado == "Por liquidar").First().Porcentaje })
            .ToList());

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.FacReglasComision)]
    public IActionResult ReglasComision(List<ReglaComisionItem> reglas)
    {
        if (!ModelState.IsValid) return View(reglas);
        datos.GuardarReglasComision(reglas, sesion.Usuario!);
        TempData["Exito"] = "Reglas de comisión guardadas. Se recalcularon las comisiones por liquidar.";
        return RedirectToAction(nameof(Comisiones));
    }
}
