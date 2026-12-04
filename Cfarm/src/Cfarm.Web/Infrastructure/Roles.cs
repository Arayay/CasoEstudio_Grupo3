namespace Cfarm.Web.Infrastructure;

/// <summary>Roles definidos en el DN01 (Usuarios del sistema). Son los roles iniciales; el administrador puede crear más.</summary>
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
