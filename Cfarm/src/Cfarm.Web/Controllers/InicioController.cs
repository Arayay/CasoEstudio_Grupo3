using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;
using Cfarm.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cfarm.Web.Controllers;

public class InicioController(DatosDemo datos, SesionActual sesion) : Controller
{
    public IActionResult Index()
    {
        var hoy = DateTime.Today;
        var ventasHoy = datos.Ventas.Where(v => v.Fecha.Date == hoy && v.Estado == "Confirmada").ToList();
        var importe = ventasHoy.Sum(v => v.Total);

        var alertas = new List<AlertaVM>();
        if (sesion.Puede(Permisos.SegUsuarios))
        {
            var pendientes = datos.Usuarios.Count(u => u.Pendiente);
            if (pendientes > 0)
                alertas.Add(new("aviso", $"{pendientes} cuenta(s) nueva(s) esperan aprobación.", "Usuarios", "Index"));
        }
        if (sesion.Puede(Permisos.LogProgramar) && datos.PedidosPorDespachar().Count > 0)
            alertas.Add(new("aviso", $"{datos.PedidosPorDespachar().Count} pedido(s) a domicilio sin entrega programada.", "Logistica", "Programar"));
        if (sesion.Puede(Permisos.IaMonitoreo))
        {
            foreach (var acuario in datos.Acuarios)
            {
                var r = datos.ResumenAcuario(acuario);
                if (r.FueraDeRango && r.Ultima is not null)
                    alertas.Add(new("error", $"{acuario.Nombre}: temperatura {Fmt.Numero(r.Ultima.Temperatura)} °C fuera del rango ({acuario.TempMin}–{acuario.TempMax} °C).", "Core", "Acuario", acuario.Id));
                foreach (var d in r.Dispositivos.Where(d => !d.Conectado))
                    alertas.Add(new("aviso", $"{d.Nombre} ({acuario.Nombre}) no envía datos desde {Fmt.Hace(d.UltimoReporte)}.", "Core", "Acuario", acuario.Id));
            }
            foreach (var e in datos.Existencias.Where(e => e.Faltante))
            {
                var p = datos.Productos.First(x => x.Id == e.ProductoId);
                alertas.Add(new("aviso", $"{p.Nombre}: el físico ({e.Fisica}) es menor que lo reservado ({e.Reservada}).", "Inventario", "Index"));
            }
            var errores = datos.ErroresSincronizacion.Count(x => x.Estado == "Sin resolver");
            if (errores > 0)
                alertas.Add(new("aviso", $"Hay {errores} errores de sincronización sin resolver.", "Integraciones", "Index"));
        }

        var vm = new InicioVM(
            ventasHoy.Count,
            importe,
            ventasHoy.Count == 0 ? 0 : Math.Round(importe / ventasHoy.Count, 2),
            datos.Pedidos.Count(p => p.Estado is "Pendiente" or "Preparación" or "Listo para retiro"),
            datos.Entregas.Count(e => e.Fecha == DateOnly.FromDateTime(hoy) && e.Estado != "Entregada"),
            alertas,
            datos.Ventas.OrderByDescending(v => v.Fecha).Take(5).ToList());

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
