using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 1 · IA y monitoreo de acuarios (COR-001 a COR-006).</summary>
[Authorize(Roles = Acceso.Core)]
public class CoreController(DatosDemo datos) : Controller
{
    public IActionResult Index() =>
        View(datos.Acuarios.Select(datos.ResumenAcuario).ToList());

    public IActionResult Acuario(int id)
    {
        var acuario = datos.Acuarios.FirstOrDefault(a => a.Id == id);
        if (acuario is null) return NotFound();
        var lecturas = datos.Lecturas.Where(l => l.AcuarioId == id).OrderBy(l => l.Fecha).ToList();
        var dispositivos = datos.Dispositivos.Where(d => d.AcuarioId == id).ToList();
        return View(new AcuarioDetalleVM(acuario, lecturas, dispositivos));
    }

    public IActionResult Agente() => View(datos.FuncionesAgente);
}
