using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 7 · Logística y gestión de entregas (LOG-001 a LOG-008).</summary>
public class LogisticaController(DatosDemo datos, SesionActual sesion) : Controller
{
    [TienePermiso(Permisos.LogEntregas, Permisos.LogProgramar)]
    public IActionResult Index()
    {
        ViewBag.PorDespachar = datos.PedidosPorDespachar();
        return View(datos.Entregas.OrderByDescending(e => e.Fecha).ThenByDescending(e => e.Id).ToList());
    }

    [TienePermiso(Permisos.LogEntregas, Permisos.LogProgramar)]
    public IActionResult Historial(int id)
    {
        var e = datos.Entregas.FirstOrDefault(x => x.Id == id);
        if (e is null) return NotFound();
        var historial = datos.HistorialEntregas.Where(h => h.EntregaId == id).OrderByDescending(h => h.Fecha).ToList();
        return View("Detalle", new DetalleVM($"Entrega del pedido {e.Pedido}", "Entregas", "Volver a entregas", Url.Action(nameof(Index))!,
        [
            new("Cliente", e.Cliente), new("Dirección", e.Direccion), new("Fecha programada", Fmt.Fecha(e.Fecha)),
            new("Responsable", string.IsNullOrEmpty(e.ResponsableNombre) ? "Sin responsable" : e.ResponsableNombre),
            new("Estado", e.Estado), new("Observación", e.Observacion ?? "—")
        ],
        "Historial de la entrega", ["Fecha y hora", "Cuenta", "Estado", "Detalle"],
        historial.Select(h => new[] { Fmt.FechaHora(h.Fecha), h.Usuario, h.Estado, h.Detalle }).ToList()));
    }

    // ---------- LOG-001: programar entrega ----------

    [HttpGet, TienePermiso(Permisos.LogProgramar)]
    public IActionResult Programar(int? pedidoId = null)
    {
        var pedidos = datos.PedidosPorDespachar();
        var pedido = pedidos.FirstOrDefault(p => p.Id == pedidoId) ?? pedidos.FirstOrDefault();
        var form = new ProgramarEntregaForm { PedidoId = pedido?.Id };
        if (pedido is not null)
        {
            // Propuesta: la fecha acordada del pedido y el repartidor con menos entregas ese día.
            var fecha = pedido.FechaAcordada < DateOnly.FromDateTime(DateTime.Today) ? DateOnly.FromDateTime(DateTime.Today) : pedido.FechaAcordada;
            form.Fecha = fecha.ToDateTime(TimeOnly.MinValue);
            form.ResponsableId = datos.Repartidores(fecha).FirstOrDefault().Usuario?.Id;
        }
        CargarListas(form.Fecha);
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.LogProgramar)]
    public IActionResult Programar(ProgramarEntregaForm form)
    {
        if (ModelState.IsValid)
        {
            var (entrega, error) = datos.ProgramarEntrega(form.PedidoId!.Value, DateOnly.FromDateTime(form.Fecha!.Value), form.ResponsableId!.Value, sesion.Usuario!);
            if (entrega is not null)
            {
                TempData["Exito"] = $"Entrega registrada para el pedido {entrega.Pedido}: {Fmt.Fecha(entrega.Fecha)} con {entrega.ResponsableNombre}.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, error!);
        }
        CargarListas(form.Fecha);
        return View(form);
    }

    // ---------- LOG-004 y LOG-006: reasignar o reprogramar ----------

    [HttpGet, TienePermiso(Permisos.LogProgramar)]
    public IActionResult Reprogramar(int id)
    {
        var e = datos.Entregas.FirstOrDefault(x => x.Id == id);
        if (e is null) return NotFound();
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        // LOG-006: si no se entregó, se propone el día siguiente a hoy.
        var fecha = e.Estado == "No entregada" || e.Fecha < hoy ? hoy.AddDays(1) : e.Fecha;
        ViewBag.Entrega = e;
        CargarRepartidores(fecha);
        return View(new ProgramarEntregaForm
        {
            EntregaId = id, PedidoId = 0, Fecha = fecha.ToDateTime(TimeOnly.MinValue),
            ResponsableId = datos.Usuarios.FirstOrDefault(u => u.NombreUsuario == e.Responsable)?.Id ?? datos.Repartidores(fecha).FirstOrDefault().Usuario?.Id
        });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.LogProgramar)]
    public IActionResult Reprogramar(ProgramarEntregaForm form)
    {
        var e = datos.Entregas.FirstOrDefault(x => x.Id == form.EntregaId);
        if (e is null) return NotFound();
        ModelState.Remove(nameof(form.PedidoId));
        if (ModelState.IsValid)
        {
            var (ok, mensaje) = datos.ReprogramarEntrega(e.Id, DateOnly.FromDateTime(form.Fecha!.Value), form.ResponsableId!.Value, sesion.Usuario!);
            if (ok)
            {
                TempData["Exito"] = $"{mensaje}: pedido {e.Pedido}.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }
        ViewBag.Entrega = e;
        CargarRepartidores(form.Fecha is DateTime f ? DateOnly.FromDateTime(f) : DateOnly.FromDateTime(DateTime.Today));
        return View(form);
    }

    // ---------- LOG-003: mis entregas ----------

    /// <summary>El servidor filtra por el usuario autenticado, no por un dato del formulario.</summary>
    [TienePermiso(Permisos.LogMisEntregas)]
    public IActionResult MisEntregas() =>
        View(datos.Entregas.Where(e => e.Responsable == sesion.Usuario!.NombreUsuario && e.Estado != "Entregada")
            .OrderBy(e => e.Fecha).ToList());

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.LogMisEntregas)]
    public IActionResult ActualizarMiEntrega(int id, string accion, string? observacion)
    {
        var error = datos.ActualizarMiEntrega(id, accion, observacion, sesion.Usuario!);
        if (error is null)
            TempData["Exito"] = accion switch
            {
                "ruta" => "Entrega en ruta.",
                "entregada" => "Entrega registrada como entregada.",
                _ => "Se registró que la entrega no se realizó. El administrador la reprogramará."
            };
        else TempData["Error"] = error;
        return RedirectToAction(nameof(MisEntregas));
    }

    private void CargarListas(DateTime? fecha)
    {
        ViewBag.Pedidos = datos.PedidosPorDespachar();
        CargarRepartidores(fecha is DateTime f ? DateOnly.FromDateTime(f) : DateOnly.FromDateTime(DateTime.Today));
    }

    private void CargarRepartidores(DateOnly fecha)
    {
        ViewBag.Repartidores = datos.Repartidores(fecha);
        ViewBag.FechaCarga = fecha;
    }
}
