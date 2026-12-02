using Cfarm.Web.Infrastructure;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 9 · Gestión de usuarios, roles y seguridad (GDU-001 a GDU-007).</summary>
[Authorize(Roles = Acceso.Usuarios)]
public class UsuariosController(DatosDemo datos) : Controller
{
    public IActionResult Index() => View(datos.Usuarios.OrderBy(u => u.NombreCompleto).ToList());

    public IActionResult Roles() => View(datos.RolesSistema);
}
