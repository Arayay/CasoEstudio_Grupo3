namespace Cfarm.Data.Entidades;

// Módulo 3 · Inventario, compras y proveedores (esquema "inv").

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activa { get; set; } = true;

    public List<Producto> Productos { get; set; } = [];
}

public class Producto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public decimal PrecioDetalle { get; set; }
    public decimal CostoUnitario { get; set; }
    public int ExistenciaMinima { get; set; }
    public bool Activo { get; set; } = true;

    public List<Existencia> Existencias { get; set; } = [];
}

public class Ubicacion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public bool Activa { get; set; } = true;
}

/// <summary>Cantidad de un producto en una ubicación. Disponible = máx(0, física − reservada).</summary>
public class Existencia
{
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int UbicacionId { get; set; }
    public Ubicacion Ubicacion { get; set; } = null!;

    public int CantidadFisica { get; set; }
    public int CantidadReservada { get; set; }

    public int Disponible => Math.Max(0, CantidadFisica - CantidadReservada);
}

public class MovimientoInventario
{
    public long Id { get; set; }
    public DateTime Fecha { get; set; }

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int UbicacionId { get; set; }
    public Ubicacion Ubicacion { get; set; } = null!;

    public string Tipo { get; set; } = "";

    /// <summary>Positiva para entradas y negativa para salidas.</summary>
    public int Cantidad { get; set; }
    public string Referencia { get; set; } = "";

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}

public class Proveedor
{
    public int Id { get; set; }
    public string Identificacion { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Activo { get; set; } = true;
}

public class OrdenCompra
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateOnly Fecha { get; set; }

    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

    public decimal Subtotal { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Transporte { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "";

    public List<OrdenCompraDetalle> Detalles { get; set; } = [];
}

public class OrdenCompraDetalle
{
    public int Id { get; set; }

    public int OrdenCompraId { get; set; }
    public OrdenCompra OrdenCompra { get; set; } = null!;

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int Cantidad { get; set; }
    public int CantidadRecibida { get; set; }
    public decimal CostoUnitario { get; set; }
}
