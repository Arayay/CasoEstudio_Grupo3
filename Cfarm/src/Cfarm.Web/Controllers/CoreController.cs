using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 1 · IA y monitoreo de acuarios (COR-001 a COR-006).</summary>
public class CoreController(DatosDemo datos, SesionActual sesion) : Controller
{
    [TienePermiso(Permisos.IaMonitoreo)]
    public IActionResult Index() =>
        View(datos.Acuarios.Select(datos.ResumenAcuario).ToList());

    [TienePermiso(Permisos.IaMonitoreo)]
    public IActionResult Acuario(int id)
    {
        var acuario = datos.Acuarios.FirstOrDefault(a => a.Id == id);
        if (acuario is null) return NotFound();
        var lecturas = datos.Lecturas.Where(l => l.AcuarioId == id).OrderBy(l => l.Fecha).ToList();
        var dispositivos = datos.Dispositivos.Where(d => d.AcuarioId == id).ToList();
        return View(new AcuarioDetalleVM(acuario, lecturas, dispositivos));
    }

    [TienePermiso(Permisos.IaAgente)]
    public IActionResult Agente() => View(datos.FuncionesAgente);

    /// <summary>Reglas y ejemplos de una función del agente. Guardar crea una versión nueva sin validar.</summary>
    [HttpGet, TienePermiso(Permisos.IaAgente)]
    public IActionResult Reglas(string? codigo = null)
    {
        var f = datos.FuncionesAgente.FirstOrDefault(x => x.Codigo == codigo) ?? datos.FuncionesAgente[0];
        var (reglas, ejemplos) = datos.ReglasAgente.GetValueOrDefault(f.Codigo);
        ViewBag.Funciones = datos.FuncionesAgente;
        ViewBag.Funcion = f;
        return View(new ReglasAgenteForm { Codigo = f.Codigo, Reglas = reglas ?? "", Ejemplos = ejemplos, IntervaloMinutos = f.IntervaloMinutos });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.IaAgente)]
    public IActionResult Reglas(ReglasAgenteForm form)
    {
        if (ModelState.IsValid && datos.GuardarReglasAgente(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(string.Empty, error);
        if (!ModelState.IsValid)
        {
            ViewBag.Funciones = datos.FuncionesAgente;
            ViewBag.Funcion = datos.FuncionesAgente.FirstOrDefault(x => x.Codigo == form.Codigo) ?? datos.FuncionesAgente[0];
            return View(form);
        }
        var f = datos.FuncionesAgente.First(x => x.Codigo == form.Codigo);
        TempData["Exito"] = $"Reglas guardadas: «{f.Nombre}» pasa a la versión {f.Version}. Valídela para que vuelva a ejecutarse.";
        return RedirectToAction(nameof(Agente));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.IaAgente)]
    public IActionResult Validar()
    {
        var n = datos.ValidarVersiones(sesion.Usuario!);
        if (n > 0) TempData["Exito"] = $"{n} {(n == 1 ? "versión validada y programada" : "versiones validadas y programadas")}.";
        else TempData["Error"] = "No hay versiones pendientes de validar.";
        return RedirectToAction(nameof(Agente));
    }
}
