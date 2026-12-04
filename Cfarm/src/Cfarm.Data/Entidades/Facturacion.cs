namespace Cfarm.Data.Entidades;

// Módulo 6 · Facturación electrónica, pagos y comisiones (esquema "fac").

public class Factura
{
    public int Id { get; set; }

    /// <summary>Consecutivo de 20 dígitos del comprobante electrónico.</summary>
    public string Consecutivo { get; set; } = "";
    public DateTime Fecha { get; set; }

    public int? VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    /// <summary>"Contado" o "Crédito".</summary>
    public string Condicion { get; set; } = "";
    public decimal Total { get; set; }
    public decimal Saldo { get; set; }
    public string EstadoHacienda { get; set; } = "";
    public DateOnly? Vencimiento { get; set; }

    public List<Pago> Pagos { get; set; } = [];
}

public class Pago
{
    public int Id { get; set; }

    public int FacturaId { get; set; }
    public Factura Factura { get; set; } = null!;

    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
    public string Metodo { get; set; } = "";
    public string? Referencia { get; set; }
}

public class Comision
{
    public int Id { get; set; }

    public int VendedorId { get; set; }
    public Usuario Vendedor { get; set; } = null!;

    /// <summary>Primer día del mes liquidado.</summary>
    public DateOnly Periodo { get; set; }
    public decimal VentasPagadas { get; set; }
    public decimal Porcentaje { get; set; }
    public string Estado { get; set; } = "";

    public decimal Monto => Math.Round(VentasPagadas * Porcentaje / 100m, 2);
}
