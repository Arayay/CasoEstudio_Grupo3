using System.Globalization;
using Cfarm.Web.Infrastructure;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Autenticación por cookie (GDU-004). En cada solicitud se comprueba que la cuenta siga activa,
// sin bloqueo y con el mismo sello de seguridad; si no, se cierra la sesión.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Cuenta/Login";
        opciones.LogoutPath = "/Cuenta/Salir";
        opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SameSite = SameSiteMode.Lax;
        opciones.Events.OnValidatePrincipal = UsuarioActualExtensiones.ValidarSesion;
    });

// Por defecto toda pantalla exige sesión iniciada; cada acción pide además su permiso (RNF-002).
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
builder.Services.AddSingleton<IAuthorizationPolicyProvider, ProveedorPoliticasPermiso>();
builder.Services.AddSingleton<IAuthorizationHandler, ManejadorPermiso>();
builder.Services.AddScoped<SesionActual>();

// Datos en memoria del prototipo. Más adelante se sustituyen por servicios que usan
// Entity Framework Core 10 y SQL Server (proyecto Cfarm.Data, aún sin conectar).
builder.Services.AddSingleton<DatosDemo>();
builder.Services.AddSingleton<IServicioCorreo, ServicioCorreo>();
builder.Services.AddSingleton<AlmacenFotos>();
builder.Services.AddSingleton<CatalogoReportes>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Inicio/Error");
    app.UseHsts();
}

// Cultura invariable para leer números y fechas de los formularios; la presentación
// (₡, dd/MM/aaaa, 24 h) se aplica con la clase Fmt.
var cultura = CultureInfo.InvariantCulture;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = [cultura],
    SupportedUICultures = [cultura],
    RequestCultureProviders = []
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}");

app.Run();
