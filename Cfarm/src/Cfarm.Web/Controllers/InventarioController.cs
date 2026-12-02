using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

/// <summary>Módulo 3 · Inventario, compras, proveedores y lotes (INV-001 a INV-028).</summary>
[Authorize(Roles = Acceso.Inventario)]
public class InventarioController(DatosDemo datos) : Controller
{
    public static readonly string[] Categorias = ["Plantas", "Peces", "Invertebrados", "Alimentos", "Aditivos", "Filtración", "Iluminación", "Hardscape", "Smart", "Otros"];

    /// <summary>INV-028: físico, reservado y disponible.</summary>
    public IActionResult Index(string? categoria = null)
    {
        var existencias = datos.ConsultarExistencias();
        if (!string.IsNullOrWhiteSpace(categoria))
            existencias = existencias.Where(e => e.Producto.Categoria == categoria).ToList();
        ViewBag.Categoria = categoria;
        ViewBag.Categorias = Categorias;
        return View(existencias);
    }

    [Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult Productos() => View(datos.Productos.OrderBy(p => p.Codigo).ToList());

    [HttpGet, Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult NuevoProducto()
    {
        ViewBag.Categorias = Categorias;
        return View(new ProductoForm());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult NuevoProducto(ProductoForm form)
    {
        if (!string.IsNullOrWhiteSpace(form.Codigo) && datos.ExisteCodigoProducto(form.Codigo))
            ModelState.AddModelError(nameof(form.Codigo), "Ya existe un producto con este código");
        if (!string.IsNullOrWhiteSpace(form.Categoria) && !Categorias.Contains(form.Categoria))
            ModelState.AddModelError(nameof(form.Categoria), "Seleccione una categoría válida");

        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = Categorias;
            return View(form);
        }

        var producto = datos.AgregarProducto(form);
        TempData["Exito"] = $"Producto {producto.Codigo} registrado correctamente.";
        return RedirectToAction(nameof(Productos));
    }

    [Authorize(Roles = Acceso.SoloAdmin)]
    public IActionResult OrdenesCompra() => View(datos.OrdenesCompra.OrderByDescending(o => o.Fecha).ToList());
}
