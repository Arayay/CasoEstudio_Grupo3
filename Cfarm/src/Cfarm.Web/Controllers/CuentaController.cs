using System.Security.Claims;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>GDU-004 Iniciar y cerrar sesión · GDU-005 Recuperar contraseña.</summary>
[AllowAnonymous]
public class CuentaController(DatosDemo datos) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        ViewData["ReturnUrl"] = returnUrl;
        ViewBag.UsuariosDemo = datos.Usuarios.Where(u => u.Activo).ToList();
        return View(new LoginForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginForm form, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        ViewBag.UsuariosDemo = datos.Usuarios.Where(u => u.Activo).ToList();
        if (!ModelState.IsValid) return View(form);

        var usuario = datos.Autenticar(form.Usuario, form.Clave);
        if (usuario is null)
        {
            // Mensaje genérico: no revela si el usuario existe.
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos, o la cuenta está inactiva.");
            return View(form);
        }

        List<Claim> claims =
        [
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new("NombreCompleto", usuario.NombreCompleto),
            new(ClaimTypes.Role, usuario.Rol)
        ];
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Inicio");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult RecuperarClave() => View(new RecuperarClaveForm());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RecuperarClave(RecuperarClaveForm form)
    {
        if (!ModelState.IsValid) return View(form);
        // Siempre el mismo mensaje, exista o no el correo.
        ViewBag.Enviado = true;
        return View(form);
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
