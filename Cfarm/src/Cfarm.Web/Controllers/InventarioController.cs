using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 3 · Inventario, compras, proveedores y lotes (INV-001 a INV-029).</summary>
public class InventarioController(DatosDemo datos, SesionActual sesion) : Controller
{
    public static readonly string[] Categorias = ["Plantas", "Peces", "Invertebrados", "Alimentos", "Aditivos", "Filtración", "Iluminación", "Hardscape", "Smart", "Otros"];

    /// <summary>INV-028: físico, reservado y disponible.</summary>
    [TienePermiso(Permisos.InvExistencias)]
    public IActionResult Index(string? categoria = null)
    {
        var existencias = datos.ConsultarExistencias();
        if (!string.IsNullOrWhiteSpace(categoria))
            existencias = existencias.Where(e => e.Producto.Categoria == categoria).ToList();
        ViewBag.Categoria = categoria;
        ViewBag.Categorias = Categorias;
        return View(existencias);
    }

    // ---------- Productos ----------

    [TienePermiso(Permisos.InvProductos)]
    public IActionResult Productos() => View(datos.Productos.OrderBy(p => p.Codigo).ToList());

    [HttpGet, TienePermiso(Permisos.InvProductos)]
    public IActionResult NuevoProducto()
    {
        ViewBag.Categorias = Categorias;
        return View(new ProductoForm());
    }

    [HttpGet, TienePermiso(Permisos.InvProductos)]
    public IActionResult EditarProducto(int id)
    {
        var p = datos.Productos.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();
        ViewBag.Categorias = Categorias;
        return View("NuevoProducto", new ProductoForm
        {
            Id = p.Id, Codigo = p.Codigo, Nombre = p.Nombre, Categoria = p.Categoria, PrecioDetalle = p.PrecioDetalle, CostoUnitario = p.CostoUnitario
        });
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.InvProductos)]
    public IActionResult NuevoProducto(ProductoForm form)
    {
        if (!string.IsNullOrWhiteSpace(form.Codigo) && datos.Productos.Any(p => p.Id != form.Id
                && string.Equals(p.Codigo.Trim(), form.Codigo.Trim(), StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError(nameof(form.Codigo), "Ya existe un producto con este código");
        if (!string.IsNullOrWhiteSpace(form.Categoria) && !Categorias.Contains(form.Categoria))
            ModelState.AddModelError(nameof(form.Categoria), "Seleccione una categoría válida");
        if (ModelState.IsValid && form.Id is not null && datos.ModificarProducto(form, sesion.Usuario!) is string error)
            ModelState.AddModelError(string.Empty, error);

        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = Categorias;
            return View(form);
        }

        if (form.Id is null)
        {
            var producto = datos.AgregarProducto(form);
            datos.AnotarProductoNuevo(producto, sesion.Usuario!);
            TempData["Exito"] = $"Producto {producto.Codigo} registrado correctamente.";
        }
        else TempData["Exito"] = $"Los cambios de {form.Codigo.Trim().ToUpperInvariant()} se guardaron.";
        return RedirectToAction(nameof(Productos));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.InvProductos)]
    public IActionResult EstadoProducto(int id, bool activo)
    {
        var error = datos.CambiarEstadoProducto(id, activo, sesion.Usuario!);
        if (error is null) TempData["Exito"] = activo ? "Producto activado." : "Producto desactivado.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Productos));
    }

    [TienePermiso(Permisos.InvProductos)]
    public IActionResult DetalleProducto(int id)
    {
        var p = datos.Productos.FirstOrDefault(x => x.Id == id);
        if (p is null) return NotFound();
        var ex = datos.Existencias.Where(e => e.ProductoId == id).ToList();
        return View("Detalle", new DetalleVM($"{p.Codigo} · {p.Nombre}", "Inventario y compras", "Volver a productos", Url.Action(nameof(Productos))!,
        [
            new("Categoría", p.Categoria), new("Precio de venta", Fmt.Crc(p.PrecioDetalle)), new("Costo unitario", Fmt.Crc(p.CostoUnitario)),
            new("Margen", p.PrecioDetalle == 0 ? "—" : $"{Fmt.Numero((p.PrecioDetalle - p.CostoUnitario) / p.PrecioDetalle * 100)} %"),
            new("Físico total", ex.Sum(e => e.Fisica).ToString()), new("Reservado", ex.Sum(e => e.Reservada).ToString()),
            new("Disponible", ex.Sum(e => e.Disponible).ToString()), new("Estado", p.Activo ? "Activo" : "Inactivo")
        ],
        "Existencias por ubicación", ["Ubicación", "#Físico", "#Reservado", "#Disponible"],
        ex.Select(e => new[] { e.Ubicacion, e.Fisica.ToString(), e.Reservada.ToString(), e.Disponible.ToString() }).ToList()));
    }

    // ---------- Órdenes de compra ----------

    [TienePermiso(Permisos.InvCompras)]
    public IActionResult OrdenesCompra() => View(datos.OrdenesCompra.OrderByDescending(o => o.Fecha).ThenByDescending(o => o.Id).ToList());

    [HttpGet, TienePermiso(Permisos.InvCompras)]
    public IActionResult NuevaOrden()
    {
        ViewBag.Productos = datos.Productos.Where(p => p.Activo).OrderBy(p => p.Codigo).ToList();
        return View(new OrdenCompraForm());
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.InvCompras)]
    public IActionResult NuevaOrden(OrdenCompraForm form)
    {
        var lineas = new List<LineaDetalle>();
        for (var i = 0; i < form.Lineas.Count; i++)
        {
            var l = form.Lineas[i];
            if (l.ProductoId is null && l.Cantidad is null && l.Precio is null) continue;
            var p = datos.Productos.FirstOrDefault(x => x.Id == l.ProductoId && x.Activo);
            if (p is null || l.Cantidad is not > 0 || l.Precio is not > 0)
                ModelState.AddModelError($"Lineas[{i}].ProductoId", "Complete producto, cantidad y costo de la línea");
            else lineas.Add(new(p.Id, p.Nombre, l.Cantidad.Value, l.Precio.Value));
        }
        if (lineas.Count == 0 && ModelState.IsValid) ModelState.AddModelError(string.Empty, "Agregue al menos una línea a la orden.");
        if (!ModelState.IsValid)
        {
            ViewBag.Productos = datos.Productos.Where(p => p.Activo).OrderBy(p => p.Codigo).ToList();
            return View(form);
        }

        var orden = datos.CrearOrdenCompra(form.Proveedor, lineas, sesion.Usuario!);
        TempData["Exito"] = $"Orden {orden.Numero} registrada y enviada a {orden.Proveedor} por {Fmt.Crc(orden.Total)}.";
        return RedirectToAction(nameof(OrdenesCompra));
    }

    [TienePermiso(Permisos.InvCompras)]
    public IActionResult DetalleOrden(int id)
    {
        var o = datos.OrdenesCompra.FirstOrDefault(x => x.Id == id);
        if (o is null) return NotFound();
        var lineas = datos.LineasOrden.GetValueOrDefault(id) ?? [];
        return View("Detalle", new DetalleVM($"Orden {o.Numero}", "Inventario y compras", "Volver a órdenes", Url.Action(nameof(OrdenesCompra))!,
        [
            new("Proveedor", o.Proveedor), new("Fecha", Fmt.Fecha(o.Fecha)), new("Líneas", o.Lineas.ToString()),
            new("Total", Fmt.Crc(o.Total)), new("Estado", o.Estado)
        ],
        "Líneas", ["Producto", "#Cantidad", "#Costo unitario", "#Importe"],
        lineas.Select(l => new[] { l.Producto, l.Cantidad.ToString(), Fmt.Crc(l.Precio), Fmt.Crc(l.Importe) }).ToList()));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.InvCompras)]
    public IActionResult RecibirOrden(int id)
    {
        var error = datos.RecibirOrden(id, sesion.Usuario!);
        if (error is null) TempData["Exito"] = "Recepción registrada. Las existencias de Bodega se actualizaron.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(OrdenesCompra));
    }

    [HttpPost, ValidateAntiForgeryToken, TienePermiso(Permisos.InvCompras)]
    public IActionResult CancelarOrden(int id)
    {
        var error = datos.CancelarOrden(id, sesion.Usuario!);
        if (error is null) TempData["Exito"] = "Orden cancelada.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(OrdenesCompra));
    }

    // ---------- INV-029: bitácora ----------

    [TienePermiso(Permisos.InvBitacora)]
    public IActionResult Bitacora(FiltroBitacora filtro) =>
        View("Bitacora", ConsultaBitacora.Armar(datos, ModuloBitacora.Inventario, filtro, "Bitácora de inventario y compras", "Inventario y compras"));
}
