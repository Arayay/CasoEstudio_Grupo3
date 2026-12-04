namespace Cfarm.Web.Infrastructure;

/// <summary>Un permiso del catálogo PERMISO. Los roles se arman marcando permisos (GDU-006, RNF-002).</summary>
public record Permiso(string Codigo, string Modulo, string Nombre, string[] RolesIniciales);

/// <summary>
/// Catálogo de permisos del BackOffice. Cada pantalla y cada acción sensible pide un permiso; el menú y los
/// botones solo se muestran si el rol del usuario lo tiene, y el servidor lo vuelve a validar en cada solicitud.
/// </summary>
public static class Permisos
{
    // IA y Acuarios
    public const string IaMonitoreo = "IA_MONITOREO";
    public const string IaAgente = "IA_AGENTE";
    // Producción
    public const string ProCultivos = "PRO_CULTIVOS";
    public const string ProEspecies = "PRO_ESPECIES";
    public const string ProBitacora = "PRO_BITACORA";
    // Inventario
    public const string InvExistencias = "INV_EXISTENCIAS";
    public const string InvProductos = "INV_PRODUCTOS";
    public const string InvCompras = "INV_COMPRAS";
    public const string InvCostos = "INV_COSTOS";
    public const string InvBitacora = "INV_BITACORA";
    // Ventas
    public const string VenPuntoVenta = "VEN_PUNTO_VENTA";
    public const string VenConsultar = "VEN_CONSULTAR";
    public const string VenAnular = "VEN_ANULAR";
    public const string VenPedidos = "VEN_PEDIDOS";
    // Clientes
    public const string CliGestionar = "CLI_GESTIONAR";
    public const string CliDesactivar = "CLI_DESACTIVAR";
    // Facturación
    public const string FacFacturas = "FAC_FACTURAS";
    public const string FacCobros = "FAC_COBROS";
    public const string FacComisiones = "FAC_COMISIONES";
    public const string FacReglasComision = "FAC_REGLAS_COMISION";
    // Logística
    public const string LogEntregas = "LOG_ENTREGAS";
    public const string LogProgramar = "LOG_PROGRAMAR";
    public const string LogMisEntregas = "LOG_MIS_ENTREGAS";
    // Reportes
    public const string RepIndicadores = "REP_INDICADORES";
    public const string RepMovimientos = "REP_MOVIMIENTOS";
    public const string RepConsultas = "REP_CONSULTAS";
    public const string RepSeguimiento = "REP_SEGUIMIENTO";
    // Usuarios y roles
    public const string SegUsuarios = "SEG_USUARIOS";
    public const string SegRoles = "SEG_ROLES";
    public const string SegBitacora = "SEG_BITACORA";
    // Integraciones
    public const string IntConsultar = "INT_CONSULTAR";
    public const string IntAdministrar = "INT_ADMINISTRAR";

    private const string A = Roles.Administrador, C = Roles.Colaborador, V = Roles.Vendedor, R = Roles.Repartidor,
        EI = Roles.EncargadoInventario, Fac = Roles.Facturacion, Fin = Roles.Financiero;

    public static readonly Permiso[] Catalogo =
    [
        new(IaMonitoreo, "IA y Acuarios", "Monitorear acuarios y dispositivos", [A]),
        new(IaAgente, "IA y Acuarios", "Configurar el agente de IA", [A]),

        new(ProCultivos, "Producción de plantas", "Registrar y consultar cultivos", [A, C]),
        new(ProEspecies, "Producción de plantas", "Administrar especies", [A]),
        new(ProBitacora, "Producción de plantas", "Consultar la bitácora de producción", [A]),

        new(InvExistencias, "Inventario y compras", "Consultar existencias", [A, C, V]),
        new(InvProductos, "Inventario y compras", "Administrar productos", [A]),
        new(InvCompras, "Inventario y compras", "Gestionar órdenes de compra", [A]),
        new(InvCostos, "Inventario y compras", "Ver costos y valor del inventario", [A]),
        new(InvBitacora, "Inventario y compras", "Consultar la bitácora de inventario", [A]),

        new(VenPuntoVenta, "Ventas y pedidos", "Usar el punto de venta", [A, C, V]),
        new(VenConsultar, "Ventas y pedidos", "Consultar ventas", [A, C, V]),
        new(VenAnular, "Ventas y pedidos", "Anular ventas", [A]),
        new(VenPedidos, "Ventas y pedidos", "Registrar y gestionar pedidos", [A, C, V]),

        new(CliGestionar, "Clientes y mayoristas", "Registrar y modificar clientes", [A, C, V]),
        new(CliDesactivar, "Clientes y mayoristas", "Desactivar clientes", [A]),

        new(FacFacturas, "Facturación y pagos", "Generar y consultar facturas", [A, Fac]),
        new(FacCobros, "Facturación y pagos", "Cuentas por cobrar y pagos", [A, Fin]),
        new(FacComisiones, "Facturación y pagos", "Consultar y liquidar comisiones", [A, Fin]),
        new(FacReglasComision, "Facturación y pagos", "Configurar reglas de comisión", [A]),

        new(LogEntregas, "Entregas", "Consultar entregas", [A, C, V]),
        new(LogProgramar, "Entregas", "Programar, asignar y reprogramar entregas", [A]),
        new(LogMisEntregas, "Entregas", "Actualizar mis entregas asignadas", [R]),

        new(RepIndicadores, "Reportes", "Indicadores de ventas", [A]),
        new(RepMovimientos, "Reportes", "Movimientos de un producto", [A, EI]),
        new(RepConsultas, "Reportes", "Catálogo de reportes y exportación", [A]),
        new(RepSeguimiento, "Reportes", "Seguimiento de entregas", [A, R]),

        new(SegUsuarios, "Usuarios y roles", "Administrar usuarios", [A]),
        new(SegRoles, "Usuarios y roles", "Administrar roles y permisos", [A]),
        new(SegBitacora, "Usuarios y roles", "Consultar la bitácora de seguridad", [A]),

        new(IntConsultar, "Integraciones", "Consultar sincronizaciones", [A, C, V]),
        new(IntAdministrar, "Integraciones", "Sincronizar y resolver errores", [A])
    ];

    /// <summary>Permisos que el rol Administrador no puede perder, para no quedar sin acceso a la seguridad.</summary>
    public static readonly string[] Esenciales = [SegUsuarios, SegRoles];

    public static bool Existe(string codigo) => Catalogo.Any(p => p.Codigo == codigo);

    public static IEnumerable<IGrouping<string, Permiso>> PorModulo() => Catalogo.GroupBy(p => p.Modulo);

    public static HashSet<string> Iniciales(string rol) =>
        Catalogo.Where(p => p.RolesIniciales.Contains(rol)).Select(p => p.Codigo).ToHashSet();
}
