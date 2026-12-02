using System.Security.Claims;

namespace Cfarm.Web.Infrastructure;

public record OpcionMenu(string Texto, string Accion, string? Roles = null)
{
    public bool Permitida(ClaimsPrincipal usuario) =>
        Roles is null || Acceso.Lista(Roles).Any(usuario.IsInRole);
}

public record ModuloMenu(string Nombre, string Controlador, string Icono, string Roles, OpcionMenu[] Opciones)
{
    public bool Permitido(ClaimsPrincipal usuario) => Acceso.Lista(Roles).Any(usuario.IsInRole);

    public IEnumerable<OpcionMenu> OpcionesPara(ClaimsPrincipal usuario) =>
        Opciones.Where(o => o.Permitida(usuario));
}

/// <summary>Los 10 módulos del IN01/DN01 con sus pantallas del prototipo.</summary>
public static class Modulos
{
    public static readonly ModuloMenu[] Todos =
    [
        new("IA y Acuarios", "Core", "thermo", Acceso.Core,
        [
            new("Acuarios", "Index"),
            new("Agente de IA", "Agente")
        ]),
        new("Producción de plantas", "Produccion", "leaf", Acceso.Produccion,
        [
            new("Cultivos", "Index"),
            new("Registrar cultivo", "Registrar"),
            new("Especies", "Especies", Acceso.SoloAdmin)
        ]),
        new("Inventario y compras", "Inventario", "box", Acceso.Inventario,
        [
            new("Existencias", "Index"),
            new("Productos", "Productos", Acceso.SoloAdmin),
            new("Órdenes de compra", "OrdenesCompra", Acceso.SoloAdmin)
        ]),
        new("Ventas y pedidos", "Ventas", "tag", Acceso.Ventas,
        [
            new("Punto de venta", "PuntoDeVenta"),
            new("Ventas", "Index"),
            new("Pedidos", "Pedidos")
        ]),
        new("Clientes y mayoristas", "Clientes", "users", Acceso.Clientes,
        [
            new("Clientes", "Index")
        ]),
        new("Facturación y pagos", "Facturacion", "receipt", Acceso.Facturacion,
        [
            new("Facturas electrónicas", "Index", Acceso.AdminFacturacion),
            new("Cuentas por cobrar", "CuentasPorCobrar", Acceso.AdminFinanciero),
            new("Comisiones", "Comisiones", Acceso.AdminFinanciero)
        ]),
        new("Entregas", "Logistica", "truck", Acceso.Logistica,
        [
            new("Entregas", "Index", Acceso.AdminVendedorColaborador),
            new("Mis entregas", "MisEntregas", Acceso.SoloRepartidor)
        ]),
        new("Reportes", "Reportes", "chart", Acceso.Reportes,
        [
            new("Indicadores de ventas", "Index", Acceso.SoloAdmin),
            new("Movimientos de producto", "Movimientos")
        ]),
        new("Usuarios y roles", "Usuarios", "shield", Acceso.Usuarios,
        [
            new("Usuarios", "Index"),
            new("Roles y permisos", "Roles")
        ]),
        new("Integraciones", "Integraciones", "sync", Acceso.Integraciones,
        [
            new("Mi Pyme Store y Odoo", "Index")
        ])
    ];

    public static IEnumerable<ModuloMenu> ParaUsuario(ClaimsPrincipal usuario) =>
        Todos.Where(m => m.Permitido(usuario) && m.OpcionesPara(usuario).Any());
}
