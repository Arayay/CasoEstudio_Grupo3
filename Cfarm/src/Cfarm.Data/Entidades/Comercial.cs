namespace Cfarm.Data.Entidades;

// Módulos 4, 5 y 7 · Clientes (esquema "cli"), ventas y pedidos (esquema "ven") y entregas (esquema "log").

public class ListaPrecios
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";

    /// <summary>Porcentaje de descuento sobre el precio de detalle.</summary>
    public decimal Descuento { get; set; }
}

public class Cliente
{
    public int Id { get; set; }
    public string Identificacion { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Correo { get; set; }

    /// <summary>"Detalle" o "Mayorista".</summary>
    public string Tipo { get; set; } = "";

    public int? ListaPreciosId { get; set; }
    public ListaPrecios? ListaPrecios { get; set; }

    public decimal LimiteCredito { get; set; }
    public bool Activo { get; set; } = true;
}

public class Venta
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateTime Fecha { get; set; }

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int? VendedorId { get; set; }
    public Usuario? Vendedor { get; set; }

    public string Canal { get; set; } = "";
    public string MetodoPago { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "";

    public List<VentaDetalle> Detalles { get; set; } = [];
}

public class VentaDetalle
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
}

public class Pedido
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateTime Fecha { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public string Origen { get; set; } = "";

    /// <summary>"Retiro" o "Domicilio".</summary>
    public string TipoEntrega { get; set; } = "";
    public DateOnly FechaAcordada { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "";

    public List<PedidoDetalle> Detalles { get; set; } = [];
}

public class PedidoDetalle
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = null!;

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Total { get; set; }
}

public class Entrega
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = null!;

    public string Direccion { get; set; } = "";
    public DateOnly Fecha { get; set; }

    public int RepartidorId { get; set; }
    public Usuario Repartidor { get; set; } = null!;

    public string Estado { get; set; } = "";
    public string? Observacion { get; set; }
}
