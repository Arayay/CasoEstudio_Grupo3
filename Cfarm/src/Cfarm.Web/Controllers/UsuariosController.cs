using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 9 · Gestión de usuarios (GDU-001, 002, 003, 006 y 007).</summary>
public class UsuariosController(DatosDemo datos, AlmacenFotos fotos, SesionActual sesion) : Controller
{
    private Usuario Yo => sesion.Usuario!;

    // ---------- GDU-007: consultar usuarios ----------

    [TienePermiso(Permisos.SegUsuarios)]
    public IActionResult Index(string? texto = null, int? rolId = null, string? estado = null)
    {
        IEnumerable<Usuario> lista = datos.Usuarios;
        if (!string.IsNullOrWhiteSpace(texto))
        {
            var t = texto.Trim();
            lista = lista.Where(u => u.NombreCompleto.Contains(t, StringComparison.OrdinalIgnoreCase)
                || u.NombreUsuario.Contains(t, StringComparison.OrdinalIgnoreCase)
                || u.Correo.Contains(t, StringComparison.OrdinalIgnoreCase));
        }
        if (rolId is not null) lista = lista.Where(u => u.RolId == rolId);
        lista = estado switch
        {
            "activos" => lista.Where(u => u.Activo),
            "inactivos" => lista.Where(u => !u.Activo && !u.Pendiente),
            "pendientes" => lista.Where(u => u.Pendiente),
            "bloqueados" => lista.Where(u => u.Bloqueado),
            _ => lista
        };

        var filas = lista.OrderByDescending(u => u.Pendiente).ThenBy(u => u.NombreCompleto)
            .Select(u => new UsuarioFilaVM(u, datos.NombreRol(u))).ToList();
        return View(new UsuariosVM(filas, datos.RolesSistema.OrderBy(r => r.Nombre).ToList(), texto, rolId, estado,
            datos.Usuarios.Count(u => u.Pendiente)));
    }

    // ---------- GDU-001: registrar usuario ----------

    [HttpGet, TienePermiso(Permisos.SegUsuarios)]
    public IActionResult Nuevo()
    {
        CargarRoles();
        return View("Formulario", new UsuarioForm());
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegUsuarios)]
    public async Task<IActionResult> Nuevo(UsuarioForm form)
    {
        if (string.IsNullOrEmpty(form.Clave))
            ModelState.AddModelError(nameof(form.Clave), "Campo obligatorio");
        if (string.IsNullOrEmpty(form.ConfirmarClave))
            ModelState.AddModelError(nameof(form.ConfirmarClave), "Campo obligatorio");
        Validar(form, null);

        string? ruta = null;
        if (ModelState.IsValid && form.Foto is { Length: > 0 })
        {
            (ruta, var error) = await fotos.GuardarAsync(form.Foto);
            if (error is not null) ModelState.AddModelError(nameof(form.Foto), error);
        }
        if (!ModelState.IsValid)
        {
            CargarRoles();
            return View("Formulario", form);
        }

        var u = datos.CrearUsuario(form, ruta, Yo);
        TempData["Exito"] = $"Usuario {u.NombreUsuario} registrado correctamente con el rol {datos.NombreRol(u)}.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- GDU-002 y GDU-003: modificar usuario, estado y rol ----------

    [HttpGet, TienePermiso(Permisos.SegUsuarios)]
    public IActionResult Editar(int id)
    {
        var u = datos.BuscarUsuario(id);
        if (u is null) return NotFound();
        CargarRoles(u);
        return View("Formulario", UsuarioForm.Desde(u));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegUsuarios)]
    public async Task<IActionResult> Editar(int id, UsuarioForm form)
    {
        var u = datos.BuscarUsuario(id);
        if (u is null) return NotFound();
        form.Id = id;
        form.FotoActual = u.FotoRuta;
        Validar(form, id);

        string? ruta = null;
        if (ModelState.IsValid && form.Foto is { Length: > 0 })
        {
            (ruta, var error) = await fotos.GuardarAsync(form.Foto);
            if (error is not null) ModelState.AddModelError(nameof(form.Foto), error);
        }
        if (ModelState.IsValid && datos.ModificarUsuario(id, form, ruta, form.QuitarFoto, Yo) is string regla)
            ModelState.AddModelError(string.Empty, regla);

        if (!ModelState.IsValid)
        {
            CargarRoles(u);
            return View("Formulario", form);
        }

        TempData["Exito"] = $"Los cambios de {u.NombreUsuario} se guardaron exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegUsuarios)]
    public IActionResult CambiarEstado(int id, bool activo)
    {
        var error = datos.CambiarEstadoUsuario(id, activo, Yo);
        if (error is null) TempData["Exito"] = activo ? "Cuenta activada." : "Cuenta desactivada. Sus sesiones abiertas se cerraron.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegUsuarios)]
    public IActionResult Desbloquear(int id)
    {
        var error = datos.DesbloquearUsuario(id, Yo);
        if (error is null) TempData["Exito"] = "Se levantó el bloqueo temporal de la cuenta.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    private void Validar(UsuarioForm form, int? id)
    {
        if (FormatoUsuario.ValidarNacimiento(form.FechaNacimiento) is string errorFecha)
            ModelState.AddModelError(nameof(form.FechaNacimiento), errorFecha);
        if (!string.IsNullOrWhiteSpace(form.Correo) && datos.ExisteCorreo(form.Correo, id))
            ModelState.AddModelError(nameof(form.Correo), "Este correo ya está registrado en otra cuenta");
        if (!string.IsNullOrWhiteSpace(form.NombreUsuario) && datos.ExisteNombreUsuario(form.NombreUsuario, id))
            ModelState.AddModelError(nameof(form.NombreUsuario), "Este nombre de usuario ya está en uso");

        // GDU-003: el rol debe existir y estar habilitado (se permite conservar el actual aunque esté inactivo).
        var rol = datos.BuscarRol(form.RolId);
        var rolActual = id is int i ? datos.BuscarUsuario(i)?.RolId : null;
        if (form.RolId is not null && (rol is null || (!rol.Activo && rol.Id != rolActual)))
            ModelState.AddModelError(nameof(form.RolId), "Seleccione un rol existente y habilitado");
    }

    private void CargarRoles(Usuario? u = null) =>
        ViewBag.Roles = datos.RolesSistema.Where(r => r.Activo || r.Id == u?.RolId).OrderBy(r => r.Nombre).ToList();

    // ---------- GDU-006: roles y permisos ----------

    [TienePermiso(Permisos.SegRoles)]
    public IActionResult Roles() =>
        View(datos.RolesSistema.OrderByDescending(r => r.EsSistema).ThenBy(r => r.Id)
            .Select(r => new RolFilaVM(r, datos.Usuarios.Count(u => u.RolId == r.Id))).ToList());

    [HttpGet, TienePermiso(Permisos.SegRoles)]
    public IActionResult NuevoRol() => View("FormularioRol", new RolForm());

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegRoles)]
    public IActionResult NuevoRol(RolForm form)
    {
        ValidarRol(form, null);
        if (!ModelState.IsValid) return View("FormularioRol", form);

        var rol = datos.CrearRol(form, Yo);
        TempData["Exito"] = $"Rol {rol.Nombre} registrado con {rol.Permisos.Count} permisos.";
        return RedirectToAction(nameof(Roles));
    }

    [HttpGet, TienePermiso(Permisos.SegRoles)]
    public IActionResult EditarRol(int id)
    {
        var rol = datos.BuscarRol(id);
        return rol is null ? NotFound() : View("FormularioRol", RolForm.Desde(rol));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegRoles)]
    public IActionResult EditarRol(int id, RolForm form)
    {
        var rol = datos.BuscarRol(id);
        if (rol is null) return NotFound();
        form.Id = id;
        form.EsSistema = rol.EsSistema;
        ValidarRol(form, id);
        if (ModelState.IsValid && datos.ModificarRol(id, form, Yo) is string regla)
            ModelState.AddModelError(string.Empty, regla);
        if (!ModelState.IsValid) return View("FormularioRol", form);

        TempData["Exito"] = $"Rol {form.Nombre.Trim()} actualizado. Los usuarios con este rol ya tienen los permisos nuevos.";
        return RedirectToAction(nameof(Roles));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.SegRoles)]
    public IActionResult EliminarRol(int id)
    {
        var error = datos.EliminarRol(id, Yo);
        if (error is null) TempData["Exito"] = "Rol eliminado.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Roles));
    }

    private void ValidarRol(RolForm form, int? id)
    {
        if (!string.IsNullOrWhiteSpace(form.Nombre) && datos.ExisteNombreRol(form.Nombre, id))
            ModelState.AddModelError(nameof(form.Nombre), "Ya existe un rol con este nombre");
        if (form.Permisos.Any(p => !Permisos.Existe(p)))
            ModelState.AddModelError(nameof(form.Permisos), "Hay permisos que no existen en el catálogo");
        if (form.Permisos.Count == 0)
            ModelState.AddModelError(nameof(form.Permisos), "Seleccione al menos un permiso");
    }

    // ---------- Bitácora de seguridad ----------

    [TienePermiso(Permisos.SegBitacora)]
    public IActionResult Bitacora(FiltroBitacora filtro) =>
        View("Bitacora", ConsultaBitacora.Armar(datos, ModuloBitacora.Seguridad, filtro, "Bitácora de seguridad", "Usuarios y roles"));
}
