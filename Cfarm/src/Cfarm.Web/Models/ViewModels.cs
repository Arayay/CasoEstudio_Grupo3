using System.ComponentModel.DataAnnotations;

namespace Cfarm.Web.Models;

// ---------- Modelos de vista ----------

public record AlertaVM(string Tipo, string Mensaje, string? Controlador = null, string? Accion = null, int? Id = null);

public record InicioVM(int VentasHoy, decimal ImporteHoy, decimal TicketPromedio, int PedidosPendientes, int EntregasHoy,
    IReadOnlyList<AlertaVM> Alertas, IReadOnlyList<Venta> UltimasVentas);

public record AcuarioResumenVM(Acuario Acuario, LecturaAmbiental? Ultima, IReadOnlyList<Dispositivo> Dispositivos, bool FueraDeRango);

public record AcuarioDetalleVM(Acuario Acuario, IReadOnlyList<LecturaAmbiental> Lecturas, IReadOnlyList<Dispositivo> Dispositivos);

public record ExistenciaVM(Producto Producto, Existencia Existencia);

public record MovimientosVM(IReadOnlyList<Producto> Productos, int? ProductoId, IReadOnlyList<MovimientoInventario> Movimientos);

public record ProductoPosVM(int Id, string Codigo, string Nombre, string Categoria, decimal Precio, int Disponible);

public record ClientePosVM(int Id, string Nombre, string Tipo, decimal Descuento);

public record PuntoDeVentaVM(IReadOnlyList<ProductoPosVM> Productos, IReadOnlyList<ClientePosVM> Clientes);

public record FilaReporte(string Etiqueta, int Cantidad, decimal Importe);

public record ReportesVM(DateOnly Desde, DateOnly Hasta, int CantidadVentas, decimal Importe, decimal TicketPromedio,
    IReadOnlyList<FilaReporte> PorVendedor, IReadOnlyList<FilaReporte> PorCanal);

public record IntegracionesVM(IReadOnlyList<Sincronizacion> Historial, IReadOnlyList<ErrorSincronizacion> Errores);

// ---------- Formularios ----------

public class LoginForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    [Display(Name = "Usuario o correo")]
    public string Usuario { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = "";
}

public class RecuperarClaveForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [Display(Name = "Correo registrado")]
    public string Correo { get; set; } = "";
}

public class ProductoForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(typeof(decimal), "0.01", "99999999", ErrorMessage = "Debe ser mayor que cero")]
    [Display(Name = "Precio de venta (₡)")]
    public decimal? PrecioDetalle { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(typeof(decimal), "0", "99999999", ErrorMessage = "No puede ser negativo")]
    [Display(Name = "Costo unitario (₡)")]
    public decimal? CostoUnitario { get; set; }
}

public class CultivoForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Especie")]
    public int? EspecieId { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Espacio de producción")]
    public int? EspacioId { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Tipo de producción")]
    public string TipoProduccion { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(1, 100000, ErrorMessage = "Debe ser un número entero mayor que cero")]
    [Display(Name = "Cantidad plantada (unidades)")]
    public int? CantidadPlantada { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de inicio")]
    public DateTime? FechaInicio { get; set; }

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }
}
