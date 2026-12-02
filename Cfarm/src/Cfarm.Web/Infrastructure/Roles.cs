namespace Cfarm.Web.Infrastructure;

/// <summary>Roles definidos en el DN01 (Usuarios del sistema).</summary>
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Colaborador = "Colaborador";
    public const string Vendedor = "Vendedor";
    public const string Repartidor = "Repartidor";
    public const string EncargadoInventario = "Encargado de inventario";
    public const string Facturacion = "Usuario de facturación";
    public const string Financiero = "Usuario financiero";
}

/// <summary>
/// Quién puede entrar a cada módulo. Se usa en los atributos [Authorize] de los controladores
/// (validación en el servidor) y en el menú (solo muestra lo habilitado para el rol).
/// </summary>
public static class Acceso
{
    private const string A = Roles.Administrador;
    private const string C = Roles.Colaborador;
    private const string V = Roles.Vendedor;

    public const string Core = A;
    public const string Produccion = A + "," + C;
    public const string Inventario = A + "," + C + "," + V;
    public const string Ventas = A + "," + C + "," + V;
    public const string Clientes = A + "," + C + "," + V;
    public const string Facturacion = A + "," + Roles.Facturacion + "," + Roles.Financiero;
    public const string Logistica = A + "," + C + "," + V + "," + Roles.Repartidor;
    public const string Reportes = A + "," + Roles.EncargadoInventario;
    public const string Usuarios = A;
    public const string Integraciones = A + "," + C + "," + V;

    // Permisos por pantalla dentro de un módulo
    public const string SoloAdmin = A;
    public const string AdminColaborador = A + "," + C;
    public const string AdminVendedorColaborador = A + "," + C + "," + V;
    public const string AdminFacturacion = A + "," + Roles.Facturacion;
    public const string AdminFinanciero = A + "," + Roles.Financiero;
    public const string SoloRepartidor = Roles.Repartidor;

    public static string[] Lista(string roles) => roles.Split(',');
}
