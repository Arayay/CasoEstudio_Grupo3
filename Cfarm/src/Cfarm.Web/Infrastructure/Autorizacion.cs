using System.Security.Claims;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Cfarm.Web.Infrastructure;

/// <summary>
/// Exige uno de los permisos indicados (RNF-002). Ejemplo: [TienePermiso(Permisos.InvProductos)].
/// El permiso se consulta en cada solicitud contra el rol actual del usuario, así un cambio de rol
/// o de permisos se aplica de inmediato sin volver a iniciar sesión.
/// </summary>
public sealed class TienePermisoAttribute : AuthorizeAttribute
{
    public const string Prefijo = "permiso:";

    public TienePermisoAttribute(params string[] permisos) => Policy = Prefijo + string.Join(",", permisos);
}

public sealed record PermisoRequisito(string[] Permisos) : IAuthorizationRequirement;

/// <summary>Crea al vuelo la política "permiso:CODIGO[,CODIGO]".</summary>
public sealed class ProveedorPoliticasPermiso(IOptions<AuthorizationOptions> opciones) : DefaultAuthorizationPolicyProvider(opciones)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string nombre)
    {
        if (!nombre.StartsWith(TienePermisoAttribute.Prefijo, StringComparison.Ordinal))
            return await base.GetPolicyAsync(nombre);

        var permisos = nombre[TienePermisoAttribute.Prefijo.Length..].Split(',', StringSplitOptions.RemoveEmptyEntries);
        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermisoRequisito(permisos))
            .Build();
    }
}

public sealed class ManejadorPermiso(DatosDemo datos) : AuthorizationHandler<PermisoRequisito>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext contexto, PermisoRequisito requisito)
    {
        if (contexto.User.IdUsuario() is int id && requisito.Permisos.Any(p => datos.TienePermiso(id, p)))
            contexto.Succeed(requisito);
        return Task.CompletedTask;
    }
}

public static class UsuarioActualExtensiones
{
    public const string ClaimSello = "Sello";

    public static int? IdUsuario(this ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public static ClaimsPrincipal CrearPrincipal(Usuario u, string rol) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.NombreUsuario),
            new Claim("NombreCompleto", u.NombreCompleto),
            new Claim(ClaimTypes.Role, rol),
            new Claim(ClaimSello, u.SelloSeguridad)
        ], CookieAuthenticationDefaults.AuthenticationScheme));

    /// <summary>
    /// Se ejecuta con cada solicitud autenticada: cierra la sesión si la cuenta se desactivó, se bloqueó,
    /// perdió su rol o cambió la contraseña (sello de seguridad distinto).
    /// </summary>
    public static async Task ValidarSesion(CookieValidatePrincipalContext contexto)
    {
        var datos = contexto.HttpContext.RequestServices.GetRequiredService<DatosDemo>();
        var id = contexto.Principal?.IdUsuario();
        var u = id is int i ? datos.BuscarUsuario(i) : null;
        var sello = contexto.Principal?.FindFirstValue(ClaimSello);

        if (u is null || !u.Activo || u.Bloqueado || u.SelloSeguridad != sello || datos.BuscarRol(u.RolId) is not { Activo: true })
        {
            contexto.RejectPrincipal();
            await contexto.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}

/// <summary>Usuario de la solicitud actual con su rol y permisos; se usa en vistas y menú.</summary>
public sealed class SesionActual(IHttpContextAccessor http, DatosDemo datos)
{
    private Usuario? _usuario;
    private bool _cargado;

    public Usuario? Usuario
    {
        get
        {
            if (!_cargado)
            {
                _cargado = true;
                var id = http.HttpContext?.User.IdUsuario();
                _usuario = id is int i ? datos.BuscarUsuario(i) : null;
            }
            return _usuario;
        }
    }

    public Rol? Rol => Usuario is null ? null : datos.BuscarRol(Usuario.RolId);

    public bool Puede(string permiso) => Usuario is not null && datos.TienePermiso(Usuario.Id, permiso);

    public bool PuedeAlguno(params string[] permisos) => permisos.Any(Puede);
}
