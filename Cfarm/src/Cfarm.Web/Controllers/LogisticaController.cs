using Cfarm.Web.Infrastructure;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 7 · Logística y gestión de entregas (LOG-001 a LOG-008).</summary>
[Authorize(Roles = Acceso.Logistica)]
public class LogisticaController(DatosDemo datos) : Controller
{
    [Authorize(Roles = Acceso.AdminVendedorColaborador)]
    public IActionResult Index() => View(datos.Entregas.OrderByDescending(e => e.Fecha).ToList());

    /// <summary>LOG-003: el servidor filtra por el usuario autenticado, no por un dato del formulario.</summary>
    [Authorize(Roles = Acceso.SoloRepartidor)]
    public IActionResult MisEntregas() =>
        View(datos.Entregas.Where(e => e.Responsable == User.Identity!.Name && e.Estado != "Entregada")
            .OrderBy(e => e.Fecha).ToList());
}
