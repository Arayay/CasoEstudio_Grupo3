using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 2 · Gestión de producción de plantas acuáticas (PRO-001 a PRO-018).</summary>
[Authorize(Roles = Acceso.Produccion)]
public class ProduccionController(DatosDemo datos) : Controller
{
    public IActionResult Index(string? estado = null, string? buscar = null)
    {
        var cultivos = datos.Cultivos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(estado)) cultivos = cultivos.Where(c => c.Estado == estado);
        if (!string.IsNullOrWhiteSpace(buscar))
            cultivos = cultivos.Where(c => c.Codigo.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                                        || c.Especie.Contains(buscar, StringComparison.OrdinalIgnoreCase));
        ViewBag.Estado = estado;
        ViewBag.Buscar = buscar;
        return View(cultivos.OrderByDescending(c => c.FechaInicio).ToList());
    }

    [HttpGet]
    public IActionResult Registrar()
    {
        CargarListas();
        return View(new CultivoForm { FechaInicio = DateTime.Today, TipoProduccion = "Única" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Registrar(CultivoForm form)
    {
        if (form.FechaInicio > DateTime.Today)
            ModelState.AddModelError(nameof(form.FechaInicio), "La fecha de inicio no puede ser posterior a hoy");
        if (form.EspecieId is not null && !datos.Especies.Any(e => e.Id == form.EspecieId && e.Activa))
            ModelState.AddModelError(nameof(form.EspecieId), "La especie no existe o está inactiva");

        if (!ModelState.IsValid)
        {
            CargarListas();
            return View(form);
        }

        var cultivo = datos.AgregarCultivo(form);
        TempData["Exito"] = $"Cultivo {cultivo.Codigo} registrado correctamente. Registrar un cultivo no aumenta las existencias de inventario.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult Especies() => View(datos.Especies);

    private void CargarListas()
    {
        ViewBag.Especies = new SelectList(datos.Especies.Where(e => e.Activa), nameof(Especie.Id), nameof(Especie.NombreCientifico));
        ViewBag.Espacios = new SelectList(datos.Espacios.Where(e => e.Activo), nameof(EspacioProduccion.Id), nameof(EspacioProduccion.Nombre));
    }
}
