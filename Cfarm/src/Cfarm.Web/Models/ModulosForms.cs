using System.ComponentModel.DataAnnotations;

namespace Cfarm.Web.Models;

// Formularios de los botones CRUD de los módulos. El servidor valida todo aunque el navegador ayude.

public class ClienteForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(@"^[0-9]-?[0-9]{3,4}-?[0-9]{4,6}$", ErrorMessage = "Formato de cédula no válido (ej.: 1-1234-0567 o 3-101-456789)")]
    [Display(Name = "Cédula")]
    public string Cedula { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Entre 3 y 120 caracteres")]
    [Display(Name = "Nombre o razón social")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(FormatoUsuario.PatronTelefono, ErrorMessage = "Formato 8888-8888")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Tipo de cliente")]
    public string Tipo { get; set; } = "Detalle";

    [Display(Name = "Lista de precios")]
    public string? ListaPrecios { get; set; }

    [Range(typeof(decimal), "0", "99999999", ErrorMessage = "No puede ser negativo")]
    [Display(Name = "Límite de crédito (₡)")]
    public decimal? LimiteCredito { get; set; }
}

public class EspecieForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Entre 3 y 80 caracteres")]
    [Display(Name = "Nombre científico")]
    public string NombreCientifico { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Entre 2 y 60 caracteres")]
    [Display(Name = "Nombre común")]
    public string NombreComun { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(1, 720, ErrorMessage = "Entre 1 y 720 días")]
    [Display(Name = "Días estimados a venta")]
    public int? DiasEstimados { get; set; }
}

public class EtapaCultivoForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Etapa")]
    public string Etapa { get; set; } = "";

    [Range(0, 100000, ErrorMessage = "No puede ser negativo")]
    [Display(Name = "Pérdidas nuevas")]
    public int PerdidasNuevas { get; set; }

    [Range(0, 100000, ErrorMessage = "No puede ser negativo")]
    [Display(Name = "Unidades cosechadas")]
    public int CosechadasNuevas { get; set; }

    [Display(Name = "Finalizar el cultivo")]
    public bool Finalizar { get; set; }
}

public class LineaForm
{
    public int? ProductoId { get; set; }

    [Range(1, 100000, ErrorMessage = "Mayor que cero")]
    public int? Cantidad { get; set; }

    [Range(typeof(decimal), "0.01", "99999999", ErrorMessage = "Mayor que cero")]
    public decimal? Precio { get; set; }
}

public class OrdenCompraForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Entre 3 y 120 caracteres")]
    [Display(Name = "Proveedor")]
    public string Proveedor { get; set; } = "";

    public List<LineaForm> Lineas { get; set; } = [new(), new(), new()];
}

public class PedidoForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Cliente")]
    public int? ClienteId { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Origen")]
    public string Origen { get; set; } = "Teléfono";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Tipo de entrega")]
    public string TipoEntrega { get; set; } = "Retiro";

    [Required(ErrorMessage = "Campo obligatorio")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha acordada")]
    public DateTime? FechaAcordada { get; set; }

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    [Display(Name = "Dirección de entrega")]
    public string? Direccion { get; set; }

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public List<LineaForm> Lineas { get; set; } = [new(), new(), new()];
}

public class FacturaForm
{
    [Required(ErrorMessage = "Seleccione una venta")]
    [Display(Name = "Venta confirmada")]
    public int? VentaId { get; set; }
}

public class PagoForm
{
    [Required(ErrorMessage = "Seleccione una factura")]
    [Display(Name = "Factura")]
    public int? FacturaId { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Range(typeof(decimal), "0.01", "99999999", ErrorMessage = "Debe ser mayor que cero")]
    [Display(Name = "Monto (₡)")]
    public decimal? Monto { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [Display(Name = "Método de pago")]
    public string Metodo { get; set; } = "";

    [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
    [Display(Name = "Referencia")]
    public string? Referencia { get; set; }
}

public class ReglaComisionItem
{
    public string Vendedor { get; set; } = "";

    [Range(typeof(decimal), "0", "30", ErrorMessage = "Entre 0 y 30 %")]
    public decimal Porcentaje { get; set; }
}

public class ProgramarEntregaForm
{
    public int? EntregaId { get; set; }

    [Required(ErrorMessage = "Seleccione un pedido")]
    [Display(Name = "Pedido")]
    public int? PedidoId { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha programada")]
    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "Seleccione el responsable")]
    [Display(Name = "Responsable")]
    public int? ResponsableId { get; set; }
}

public class ReglasAgenteForm
{
    [Required]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(2000, ErrorMessage = "Máximo 2000 caracteres")]
    [Display(Name = "Reglas")]
    public string Reglas { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Máximo 2000 caracteres")]
    [Display(Name = "Ejemplos")]
    public string? Ejemplos { get; set; }

    [Range(5, 1440, ErrorMessage = "Entre 5 y 1440 minutos")]
    [Display(Name = "Intervalo (minutos)")]
    public int IntervaloMinutos { get; set; }
}

/// <summary>Ficha de solo lectura que comparten los botones "Ver detalle".</summary>
public record DetalleVM(string Titulo, string Migas, string VolverTexto, string VolverUrl,
    IReadOnlyList<KeyValuePair<string, string>> Campos,
    string? TablaTitulo = null, string[]? Columnas = null, IReadOnlyList<string[]>? Filas = null,
    string? Parcial = null, object? ModeloParcial = null);
