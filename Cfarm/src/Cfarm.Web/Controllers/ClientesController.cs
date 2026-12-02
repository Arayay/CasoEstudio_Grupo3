using Cfarm.Web.Infrastructure;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 5 · Clientes, mayoristas y vendedores en ruta (CLI-001 a CLI-012).</summary>
[Authorize(Roles = Acceso.Clientes)]
public class ClientesController(DatosDemo datos) : Controller
{
    public IActionResult Index(string? tipo = null, string? buscar = null)
    {
        var clientes = datos.Clientes.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(tipo)) clientes = clientes.Where(c => c.Tipo == tipo);
        if (!string.IsNullOrWhiteSpace(buscar))
            clientes = clientes.Where(c => c.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                                        || c.Cedula.Contains(buscar, StringComparison.OrdinalIgnoreCase));
        ViewBag.Tipo = tipo;
        ViewBag.Buscar = buscar;
        return View(clientes.OrderBy(c => c.Nombre).ToList());
    }
}
