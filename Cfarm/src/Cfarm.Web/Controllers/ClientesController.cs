using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 5 · Clientes, mayoristas y vendedores en ruta (CLI-001 a CLI-012).</summary>
[TienePermiso(Permisos.CliGestionar)]
public class ClientesController(DatosDemo datos, SesionActual sesion) : Controller
{
    public static readonly string[] Listas = ["Mayorista A", "Mayorista B"];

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

    [HttpGet]
    public IActionResult Nuevo() => View("Formulario", new ClienteForm());

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var c = datos.Clientes.FirstOrDefault(x => x.Id == id);
        if (c is null) return NotFound();
        return View("Formulario", new ClienteForm
        {
            Id = c.Id, Cedula = c.Cedula, Nombre = c.Nombre, Telefono = c.Telefono, Correo = c.Correo,
            Tipo = c.Tipo, ListaPrecios = c.ListaPrecios, LimiteCredito = c.LimiteCredito
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Guardar(ClienteForm form)
    {
        if (form.Tipo is not ("Detalle" or "Mayorista")) ModelState.AddModelError(nameof(form.Tipo), "Seleccione un tipo válido");
        if (form.Tipo == "Mayorista" && !Listas.Contains(form.ListaPrecios))
            ModelState.AddModelError(nameof(form.ListaPrecios), "Seleccione la lista de precios del mayorista");
        if (ModelState.IsValid && datos.GuardarCliente(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(string.Empty, error);
        if (!ModelState.IsValid) return View("Formulario", form);

        TempData["Exito"] = form.Id is null ? $"Cliente {form.Nombre.Trim()} registrado correctamente." : "Los cambios del cliente se guardaron.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.CliDesactivar)]
    public IActionResult CambiarEstado(int id, bool activo)
    {
        var error = datos.CambiarEstadoCliente(id, activo, sesion.Usuario!);
        if (error is null) TempData["Exito"] = activo ? "Cliente activado." : "Cliente desactivado.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    /// <summary>CLI: historial de compras del cliente.</summary>
    public IActionResult Historial(int id)
    {
        var c = datos.Clientes.FirstOrDefault(x => x.Id == id);
        if (c is null) return NotFound();
        var ventas = datos.Ventas.Where(v => v.Cliente == c.Nombre).OrderByDescending(v => v.Fecha).ToList();
        return View("Detalle", new DetalleVM($"Historial de {c.Nombre}", "Clientes y mayoristas", "Volver a clientes", Url.Action(nameof(Index))!,
        [
            new("Cédula", c.Cedula), new("Tipo", c.Tipo), new("Teléfono", c.Telefono), new("Correo", c.Correo),
            new("Lista de precios", c.ListaPrecios ?? "Detalle"),
            new("Límite de crédito", c.Tipo == "Mayorista" ? Fmt.Crc(c.LimiteCredito) : "—"),
            new("Saldo pendiente", Fmt.Crc(c.SaldoPendiente)),
            new("Compras confirmadas", Fmt.Crc(ventas.Where(v => v.Estado == "Confirmada").Sum(v => v.Total)))
        ],
        "Compras", ["Número", "Fecha", "Canal", "Pago", "#Total", "Estado"],
        ventas.Select(v => new[] { v.Numero, Fmt.FechaHora(v.Fecha), v.Canal, v.MetodoPago, Fmt.Crc(v.Total), v.Estado }).ToList()));
    }
}
