using Cfarm.Web.Infrastructure;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 6 · Facturación electrónica, pagos, crédito y comisiones (FAE-001 a FAE-007).</summary>
[Authorize(Roles = Acceso.Facturacion)]
public class FacturacionController(DatosDemo datos) : Controller
{
    [Authorize(Roles = Acceso.AdminFacturacion)]
    public IActionResult Index() => View(datos.Facturas.OrderByDescending(f => f.Fecha).ToList());

    [Authorize(Roles = Acceso.AdminFinanciero)]
    public IActionResult CuentasPorCobrar() =>
        View(datos.Facturas.Where(f => f.Saldo > 0 && f.Condicion == "Crédito").OrderBy(f => f.Vencimiento).ToList());

    [Authorize(Roles = Acceso.AdminFinanciero)]
    public IActionResult Comisiones() => View(datos.Comisiones);
}
