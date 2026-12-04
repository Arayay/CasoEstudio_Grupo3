namespace Cfarm.Web.Models;

// Registros simplificados para el prototipo. Los nombres siguen el modelo de datos de las
// historias de usuario; en el sistema real serán entidades de Entity Framework Core 10.

// Usuario, Rol, TokenRecuperacion y RegistroBitacora están en Seguridad.cs.

public record Producto(int Id, string Codigo, string Nombre, string Categoria, decimal PrecioDetalle, decimal CostoUnitario, bool Activo);

public record Existencia(int ProductoId, string Ubicacion, int Fisica, int Reservada)
{
    /// <summary>INV-028: disponible = máximo entre cero y físico menos reservas activas.</summary>
    public int Disponible => Math.Max(0, Fisica - Reservada);
    public bool Faltante => Fisica < Reservada;
}

public record MovimientoInventario(DateTime Fecha, int ProductoId, string Tipo, int Cantidad, string Ubicacion, string Referencia, string Usuario);

public record OrdenCompra(int Id, string Numero, DateOnly Fecha, string Proveedor, int Lineas, decimal Total, string Estado);

public record Especie(int Id, string NombreCientifico, string NombreComun, int DiasEstimados, bool Activa);

public record EspacioProduccion(int Id, string Nombre, string Tipo, bool Activo);

public record Cultivo(int Id, string Codigo, string Especie, string Espacio, string TipoProduccion, int CantidadPlantada,
    int Perdidas, int Cosechadas, int Ingresadas, string Etapa, DateOnly FechaInicio, string Estado)
{
    public int PendientesDeIngreso => Cosechadas - Ingresadas;
}

public record Acuario(int Id, string Nombre, string Ubicacion, decimal TempMin, decimal TempMax, decimal HumMin, decimal HumMax);

public record LecturaAmbiental(int AcuarioId, DateTime Fecha, decimal Temperatura, decimal Humedad);

public record Dispositivo(int Id, int AcuarioId, string Nombre, string Tipo, bool Conectado, DateTime UltimoReporte, string? Error, string? EstadoLuz);

public record FuncionAgente(string Codigo, string Nombre, int Version, string Estado, int IntervaloMinutos, DateTime? ProximaEjecucion, string UltimoResultado);

public record Cliente(int Id, string Cedula, string Nombre, string Telefono, string Correo, string Tipo, string? ListaPrecios,
    decimal DescuentoLista, decimal LimiteCredito, decimal SaldoPendiente, bool Activo);

public record Venta(int Id, string Numero, DateTime Fecha, string Cliente, string Vendedor, string Canal, string MetodoPago, decimal Total, string Estado,
    decimal? MontoRecibido = null, decimal? Vuelto = null, string? MotivoAnulacion = null);

public record Pedido(int Id, string Numero, DateTime Fecha, string Cliente, string Origen, string TipoEntrega, DateOnly FechaAcordada, decimal Total, string Estado,
    string? Direccion = null, string? Observaciones = null);

/// <summary>Línea de una venta, un pedido o una orden de compra.</summary>
public record LineaDetalle(int ProductoId, string Producto, int Cantidad, decimal Precio)
{
    public decimal Importe => Cantidad * Precio;
}

/// <summary>HISTORIAL_ENTREGA (LOG-001, LOG-004, LOG-006).</summary>
public record HistorialEntrega(int EntregaId, DateTime Fecha, string Usuario, string Estado, string Detalle);

/// <summary>Pago recibido de una factura.</summary>
public record Pago(int Id, int FacturaId, DateTime Fecha, decimal Monto, string Metodo, string? Referencia, string Usuario);

public record Entrega(int Id, string Pedido, string Cliente, string Direccion, DateOnly Fecha, string Responsable, string ResponsableNombre, string Estado, string? Observacion);

public record Factura(int Id, string Consecutivo, DateTime Fecha, string Cliente, string Condicion, decimal Total, decimal Saldo, string EstadoHacienda, DateOnly? Vencimiento)
{
    public string EstadoPago => Saldo == 0 ? "Pagada" : Saldo < Total ? "Parcial" : "Pendiente";
}

public record Comision(string Vendedor, string Periodo, decimal VentasPagadas, decimal Porcentaje, string Estado)
{
    public decimal Monto => Math.Round(VentasPagadas * Porcentaje / 100m, 2);
}

public record Sincronizacion(int Id, string Plataforma, DateTime Fecha, string Tipo, string Entidad, int Procesados, int Errores, string Resultado);

public record ErrorSincronizacion(int Id, string Plataforma, DateTime Fecha, string Entidad, string IdOrigen, string Mensaje, string Estado);
