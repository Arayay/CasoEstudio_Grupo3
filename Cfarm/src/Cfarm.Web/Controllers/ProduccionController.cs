using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 2 · Gestión de producción de plantas acuáticas (PRO-001 a PRO-019).</summary>
public class ProduccionController(DatosDemo datos, SesionActual sesion) : Controller
{
    public static readonly string[] Etapas = ["Plantado", "Enraizamiento", "Crecimiento", "Listo para venta"];

    [TienePermiso(Permisos.ProCultivos)]
    public IActionResult Index(string? estado = null, string? buscar = null)
    {
        var cultivos = datos.Cultivos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(estado)) cultivos = cultivos.Where(c => c.Estado == estado);
        if (!string.IsNullOrWhiteSpace(buscar))
            cultivos = cultivos.Where(c => c.Codigo.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                                        || c.Especie.Contains(buscar, StringComparison.OrdinalIgnoreCase));
        ViewBag.Estado = estado;
        ViewBag.Buscar = buscar;
        return View(cultivos.OrderByDescending(c => c.FechaInicio).ToList());
    }

    [HttpGet, TienePermiso(Permisos.ProCultivos)]
    public IActionResult Registrar()
    {
        CargarListas();
        return View(new CultivoForm { FechaInicio = DateTime.Today, TipoProduccion = "Única" });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.ProCultivos)]
    public IActionResult Registrar(CultivoForm form)
    {
        if (form.FechaInicio > DateTime.Today)
            ModelState.AddModelError(nameof(form.FechaInicio), "La fecha de inicio no puede ser posterior a hoy");
        if (form.EspecieId is not null && !datos.Especies.Any(e => e.Id == form.EspecieId && e.Activa))
            ModelState.AddModelError(nameof(form.EspecieId), "La especie no existe o está inactiva");
        if (form.EspacioId is not null && !datos.Espacios.Any(e => e.Id == form.EspacioId && e.Activo))
            ModelState.AddModelError(nameof(form.EspacioId), "El espacio no existe o está inactivo");

        if (!ModelState.IsValid)
        {
            CargarListas();
            return View(form);
        }

        var cultivo = datos.AgregarCultivo(form);
        datos.AnotarCultivoNuevo(cultivo, sesion.Usuario!);
        TempData["Exito"] = $"Cultivo {cultivo.Codigo} registrado correctamente. Registrar un cultivo no aumenta las existencias de inventario.";
        return RedirectToAction(nameof(Index));
    }

    [TienePermiso(Permisos.ProCultivos)]
    public IActionResult Detalle(int id)
    {
        var c = datos.Cultivos.FirstOrDefault(x => x.Id == id);
        if (c is null) return NotFound();
        var bitacora = datos.Bitacora.Where(b => b.Modulo == ModuloBitacora.Produccion && b.IdRegistro == c.Codigo)
            .OrderByDescending(b => b.FechaHora).ToList();
        return View("Detalle", new DetalleVM($"Cultivo {c.Codigo}", "Producción de plantas", "Volver a cultivos", Url.Action(nameof(Index))!,
        [
            new("Especie", c.Especie), new("Espacio", c.Espacio), new("Tipo de producción", c.TipoProduccion),
            new("Fecha de inicio", Fmt.Fecha(c.FechaInicio)), new("Días transcurridos", (DateOnly.FromDateTime(DateTime.Today).DayNumber - c.FechaInicio.DayNumber).ToString()),
            new("Plantadas", c.CantidadPlantada.ToString()), new("Pérdidas", c.Perdidas.ToString()), new("Cosechadas", c.Cosechadas.ToString()),
            new("Unidades vivas", (c.CantidadPlantada - c.Perdidas - c.Cosechadas).ToString()), new("Etapa", c.Etapa), new("Estado", c.Estado)
        ],
        "Cambios registrados", ["Fecha y hora", "Cuenta", "Acción", "Detalle"],
        bitacora.Select(b => new[] { Fmt.FechaHora(b.FechaHora), b.Usuario, b.Accion, b.Detalle }).ToList()));
    }

    [HttpGet, TienePermiso(Permisos.ProCultivos)]
    public IActionResult Etapa(int id)
    {
        var c = datos.Cultivos.FirstOrDefault(x => x.Id == id);
        if (c is null) return NotFound();
        if (c.Estado != "En proceso") { TempData["Error"] = "Solo se actualizan cultivos en proceso."; return RedirectToAction(nameof(Index)); }
        ViewBag.Cultivo = c;
        return View(new EtapaCultivoForm { Id = id, Etapa = c.Etapa });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.ProCultivos)]
    public IActionResult Etapa(EtapaCultivoForm form)
    {
        var c = datos.Cultivos.FirstOrDefault(x => x.Id == form.Id);
        if (c is null) return NotFound();
        if (!Etapas.Contains(form.Etapa)) ModelState.AddModelError(nameof(form.Etapa), "Seleccione una etapa válida");
        if (ModelState.IsValid && datos.ActualizarCultivo(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(string.Empty, error);
        if (!ModelState.IsValid)
        {
            ViewBag.Cultivo = c;
            return View(form);
        }
        TempData["Exito"] = $"Cultivo {c.Codigo} actualizado." + (form.CosechadasNuevas > 0 ? $" Se ingresaron {form.CosechadasNuevas} unidades cosechadas al inventario." : "");
        return RedirectToAction(nameof(Index));
    }

    // ---------- Especies ----------

    [TienePermiso(Permisos.ProEspecies)]
    public IActionResult Especies() => View(datos.Especies.OrderBy(e => e.NombreCientifico).ToList());

    [HttpGet, TienePermiso(Permisos.ProEspecies)]
    public IActionResult NuevaEspecie() => View("FormularioEspecie", new EspecieForm());

    [HttpGet, TienePermiso(Permisos.ProEspecies)]
    public IActionResult EditarEspecie(int id)
    {
        var e = datos.Especies.FirstOrDefault(x => x.Id == id);
        if (e is null) return NotFound();
        return View("FormularioEspecie", new EspecieForm { Id = e.Id, NombreCientifico = e.NombreCientifico, NombreComun = e.NombreComun, DiasEstimados = e.DiasEstimados });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.ProEspecies)]
    public IActionResult GuardarEspecie(EspecieForm form)
    {
        if (ModelState.IsValid && datos.GuardarEspecie(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(nameof(form.NombreCientifico), error);
        if (!ModelState.IsValid) return View("FormularioEspecie", form);
        TempData["Exito"] = form.Id is null ? $"Especie {form.NombreCientifico.Trim()} registrada correctamente." : "Los cambios de la especie se guardaron.";
        return RedirectToAction(nameof(Especies));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.ProEspecies)]
    public IActionResult EstadoEspecie(int id, bool activa)
    {
        var error = datos.CambiarEstadoEspecie(id, activa, sesion.Usuario!);
        if (error is null) TempData["Exito"] = activa ? "Especie activada." : "Especie desactivada.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Especies));
    }

    // ---------- PRO-019: bitácora ----------

    [TienePermiso(Permisos.ProBitacora)]
    public IActionResult Bitacora(FiltroBitacora filtro) =>
        View("Bitacora", ConsultaBitacora.Armar(datos, ModuloBitacora.Produccion, filtro, "Bitácora de producción", "Producción de plantas"));

    private void CargarListas()
    {
        ViewBag.Especies = new SelectList(datos.Especies.Where(e => e.Activa), nameof(Especie.Id), nameof(Especie.NombreCientifico));
        ViewBag.Espacios = new SelectList(datos.Espacios.Where(e => e.Activo), nameof(EspacioProduccion.Id), nameof(EspacioProduccion.Nombre));
    }
}
