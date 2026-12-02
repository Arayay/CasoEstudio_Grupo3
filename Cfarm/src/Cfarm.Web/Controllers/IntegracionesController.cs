using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 10 · Integración y sincronización con Mi Pyme Store y Odoo (ISS-001 a ISS-006).</summary>
[Authorize(Roles = Acceso.Integraciones)]
public class IntegracionesController(DatosDemo datos) : Controller
{
    public IActionResult Index() =>
        View(new IntegracionesVM(
            datos.Sincronizaciones.OrderByDescending(s => s.Fecha).ToList(),
            datos.ErroresSincronizacion.OrderByDescending(e => e.Fecha).ToList()));

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult Sincronizar(string plataforma)
    {
        TempData["Exito"] = $"Sincronización manual con {plataforma} solicitada.";
        return RedirectToAction(nameof(Index));
    }
}
