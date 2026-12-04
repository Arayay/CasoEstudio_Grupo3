using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 10 · Integración y sincronización con Mi Pyme Store y Odoo (ISS-001 a ISS-006).</summary>
[TienePermiso(Permisos.IntConsultar)]
public class IntegracionesController(DatosDemo datos, SesionActual sesion) : Controller
{
    public IActionResult Index() =>
        View(new IntegracionesVM(
            datos.Sincronizaciones.OrderByDescending(s => s.Fecha).ToList(),
            datos.ErroresSincronizacion.OrderByDescending(e => e.Fecha).ToList()));

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.IntAdministrar)]
    public IActionResult Sincronizar(string plataforma)
    {
        if (plataforma is not ("Mi Pyme Store" or "Odoo")) return BadRequest();
        // Simulación: en el sistema real se llama al servicio externo y se registran los resultados.
        var entidad = plataforma == "Odoo" ? "Pedidos" : "Existencias";
        var procesados = plataforma == "Odoo" ? datos.Pedidos.Count(p => p.Origen == "Odoo") : datos.Existencias.Count;
        lock (datos.Sincronizaciones)
            datos.Sincronizaciones.Add(new(datos.Sincronizaciones.Max(s => s.Id) + 1, plataforma, DateTime.Now, "Manual", entidad, procesados, 0, "Exitosa"));
        var u = sesion.Usuario!;
        datos.AnotarBitacora(u.Id, u.NombreUsuario, ModuloBitacora.Integraciones, "INSERT", "SINCRONIZACION", plataforma, $"Sincronización manual de {entidad}: {procesados} registros");
        TempData["Exito"] = $"Sincronización manual con {plataforma} completada: {procesados} registros de {entidad.ToLowerInvariant()}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.IntAdministrar)]
    public IActionResult Resolver(int id)
    {
        var i = datos.ErroresSincronizacion.FindIndex(e => e.Id == id);
        if (i < 0) return NotFound();
        datos.ErroresSincronizacion[i] = datos.ErroresSincronizacion[i] with { Estado = "Resuelto" };
        var u = sesion.Usuario!;
        datos.AnotarBitacora(u.Id, u.NombreUsuario, ModuloBitacora.Integraciones, "UPDATE", "ERROR_SINCRONIZACION", id.ToString(), "Error marcado como resuelto");
        TempData["Exito"] = "Error marcado como resuelto.";
        return RedirectToAction(nameof(Index));
    }
}
