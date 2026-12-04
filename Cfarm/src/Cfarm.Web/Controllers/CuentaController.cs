using System.Net;
using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>GDU-004 Iniciar y cerrar sesión · Crear cuenta · GDU-005 Recuperar contraseña.</summary>
[AllowAnonymous]
public class CuentaController(DatosDemo datos, IServicioCorreo correo, IWebHostEnvironment entorno) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        PrepararLogin(returnUrl);
        return View(new LoginForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginForm form, string? returnUrl = null)
    {
        PrepararLogin(returnUrl);
        if (!ModelState.IsValid) return View(form);

        var resultado = datos.IniciarSesion(form.Usuario, form.Clave, out var usuario);
        switch (resultado)
        {
            case ResultadoLogin.Bloqueado:
                var minutos = usuario?.BloqueadoHasta is DateTime b ? Math.Max(1, (int)Math.Ceiling((b - DateTime.Now).TotalMinutes)) : 15;
                ModelState.AddModelError(string.Empty, $"Cuenta bloqueada temporalmente por intentos fallidos. Intente de nuevo en {minutos} minutos o restablezca la contraseña.");
                return View(form);
            case ResultadoLogin.Pendiente:
                ModelState.AddModelError(string.Empty, "Su cuenta está pendiente de aprobación. El administrador debe asignarle un rol.");
                return View(form);
            case ResultadoLogin.Inactivo:
                ModelState.AddModelError(string.Empty, "La cuenta está inactiva. Comuníquese con el administrador.");
                return View(form);
            case ResultadoLogin.Invalido:
                // Mensaje genérico: no revela si el usuario o el correo existen.
                ModelState.AddModelError(string.Empty, "Usuario, correo o contraseña incorrectos.");
                return View(form);
        }

        var principal = UsuarioActualExtensiones.CrearPrincipal(usuario!, datos.NombreRol(usuario!));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Inicio");
    }

    private void PrepararLogin(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        ViewBag.UsuariosDemo = datos.Usuarios.Where(u => u.Activo && !u.Pendiente)
            .Select(u => new UsuarioFilaVM(u, datos.NombreRol(u))).ToList();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // ---------- Crear cuenta ----------

    [HttpGet]
    public IActionResult Registrar()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        return View(new CuentaNuevaForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Registrar(CuentaNuevaForm form)
    {
        if (FormatoUsuario.ValidarNacimiento(form.FechaNacimiento) is string errorFecha)
            ModelState.AddModelError(nameof(form.FechaNacimiento), errorFecha);
        if (!string.IsNullOrWhiteSpace(form.Correo) && datos.ExisteCorreo(form.Correo))
            ModelState.AddModelError(nameof(form.Correo), "Este correo ya está registrado");
        if (!string.IsNullOrWhiteSpace(form.NombreUsuario) && datos.ExisteNombreUsuario(form.NombreUsuario))
            ModelState.AddModelError(nameof(form.NombreUsuario), "Este nombre de usuario ya está en uso");
        if (!ModelState.IsValid) return View(form);

        var u = datos.RegistrarCuenta(form);
        TempData["CuentaCreada"] = u.NombreUsuario;
        return RedirectToAction(nameof(CuentaCreada));
    }

    [HttpGet]
    public IActionResult CuentaCreada()
    {
        if (TempData["CuentaCreada"] is not string usuario) return RedirectToAction(nameof(Login));
        ViewBag.Usuario = usuario;
        return View();
    }

    // ---------- GDU-005: recuperar contraseña ----------

    [HttpGet]
    public IActionResult RecuperarClave() => View(new RecuperarClaveForm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RecuperarClave(RecuperarClaveForm form)
    {
        if (!ModelState.IsValid) return View(form);

        var solicitud = datos.GenerarTokenRecuperacion(form.Correo);
        if (solicitud is var (usuario, token))
        {
            var enlace = Url.Action(nameof(Restablecer), "Cuenta", new { token }, Request.Scheme)!;
            var html =
                $"<p>Hola {WebUtility.HtmlEncode(usuario.Nombre)}:</p>" +
                "<p>Recibimos una solicitud para restablecer la contraseña de su cuenta del Sistema Integral de Gestión de Cfarm.</p>" +
                $"<p><a href=\"{WebUtility.HtmlEncode(enlace)}\">Restablecer contraseña</a></p>" +
                $"<p>El enlace es de uso único y vence en {DatosDemo.VigenciaToken.TotalMinutes} minutos. Si no hizo la solicitud, ignore este correo.</p>";
            var archivo = await correo.EnviarAsync(usuario.Correo, "Cfarm · Restablecer contraseña", html);

            // Solo en desarrollo, sin servidor de correo: se muestra el enlace para la demostración.
            if (archivo is not null && entorno.IsDevelopment()) ViewBag.EnlaceDemo = enlace;
        }

        // Siempre el mismo mensaje, exista o no el correo.
        ViewBag.Enviado = true;
        return View(form);
    }

    [HttpGet]
    public IActionResult Restablecer(string? token)
    {
        if (datos.ValidarTokenRecuperacion(token) is null) return View("EnlaceInvalido");
        return View(new RestablecerClaveForm { Token = token! });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Restablecer(RestablecerClaveForm form)
    {
        if (datos.ValidarTokenRecuperacion(form.Token) is null) return View("EnlaceInvalido");
        if (!ModelState.IsValid) return View(form);

        datos.RestablecerClave(form.Token, form.Clave);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Exito"] = "Contraseña actualizada. Inicie sesión con su nueva contraseña.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
