namespace Cfarm.Web.Infrastructure;

/// <summary>Una pantalla del menú y el permiso que exige.</summary>
public record OpcionMenu(string Texto, string Accion, string Permiso);

public record ModuloMenu(string Nombre, string Controlador, string Icono, OpcionMenu[] Opciones)
{
    public IEnumerable<OpcionMenu> OpcionesPara(SesionActual sesion) => Opciones.Where(o => sesion.Puede(o.Permiso));

    /// <summary>Permisos del catálogo que pertenecen a este módulo (para la matriz de roles).</summary>
    public IEnumerable<string> PermisosDelModulo => Permisos.Catalogo.Where(p => p.Modulo == Nombre).Select(p => p.Codigo);
}

/// <summary>Los 10 módulos del IN01/DN01. El menú solo muestra las pantallas permitidas para el rol.</summary>
public static class Modulos
{
    public static readonly ModuloMenu[] Todos =
    [
        new("IA y Acuarios", "Core", "thermo",
        [
            new("Acuarios", "Index", Permisos.IaMonitoreo),
            new("Agente de IA", "Agente", Permisos.IaAgente)
        ]),
        new("Producción de plantas", "Produccion", "leaf",
        [
            new("Cultivos", "Index", Permisos.ProCultivos),
            new("Registrar cultivo", "Registrar", Permisos.ProCultivos),
            new("Especies", "Especies", Permisos.ProEspecies),
            new("Bitácora", "Bitacora", Permisos.ProBitacora)
        ]),
        new("Inventario y compras", "Inventario", "box",
        [
            new("Existencias", "Index", Permisos.InvExistencias),
            new("Productos", "Productos", Permisos.InvProductos),
            new("Órdenes de compra", "OrdenesCompra", Permisos.InvCompras),
            new("Bitácora", "Bitacora", Permisos.InvBitacora)
        ]),
        new("Ventas y pedidos", "Ventas", "tag",
        [
            new("Punto de venta", "PuntoDeVenta", Permisos.VenPuntoVenta),
            new("Ventas", "Index", Permisos.VenConsultar),
            new("Pedidos", "Pedidos", Permisos.VenPedidos)
        ]),
        new("Clientes y mayoristas", "Clientes", "users",
        [
            new("Clientes", "Index", Permisos.CliGestionar)
        ]),
        new("Facturación y pagos", "Facturacion", "receipt",
        [
            new("Facturas electrónicas", "Index", Permisos.FacFacturas),
            new("Cuentas por cobrar", "CuentasPorCobrar", Permisos.FacCobros),
            new("Comisiones", "Comisiones", Permisos.FacComisiones)
        ]),
        new("Entregas", "Logistica", "truck",
        [
            new("Entregas", "Index", Permisos.LogEntregas),
            new("Mis entregas", "MisEntregas", Permisos.LogMisEntregas)
        ]),
        new("Reportes", "Reportes", "chart",
        [
            new("Indicadores de ventas", "Index", Permisos.RepIndicadores),
            new("Catálogo de reportes", "Catalogo", Permisos.RepConsultas),
            new("Movimientos de producto", "Movimientos", Permisos.RepMovimientos),
            new("Seguimiento de entregas", "Seguimiento", Permisos.RepSeguimiento)
        ]),
        new("Usuarios y roles", "Usuarios", "shield",
        [
            new("Usuarios", "Index", Permisos.SegUsuarios),
            new("Roles y permisos", "Roles", Permisos.SegRoles),
            new("Bitácora de seguridad", "Bitacora", Permisos.SegBitacora)
        ]),
        new("Integraciones", "Integraciones", "sync",
        [
            new("Mi Pyme Store y Odoo", "Index", Permisos.IntConsultar)
        ])
    ];

    public static IEnumerable<ModuloMenu> ParaUsuario(SesionActual sesion) =>
        Todos.Where(m => m.OpcionesPara(sesion).Any());
}
