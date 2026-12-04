namespace Cfarm.Data.Entidades;

// Módulos 1 y 10 · IA y acuarios (esquema "ia") e integraciones (esquema "intg").

public class Acuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Ubicacion { get; set; } = "";
    public decimal TemperaturaMin { get; set; }
    public decimal TemperaturaMax { get; set; }
    public decimal HumedadMin { get; set; }
    public decimal HumedadMax { get; set; }
    public bool Activo { get; set; } = true;

    public List<Dispositivo> Dispositivos { get; set; } = [];
}

public class Dispositivo
{
    public int Id { get; set; }

    public int AcuarioId { get; set; }
    public Acuario Acuario { get; set; } = null!;

    public string Nombre { get; set; } = "";

    /// <summary>"Sensor MOES" o "Luminaria".</summary>
    public string Tipo { get; set; } = "";
    public bool Conectado { get; set; }
    public DateTime? UltimoReporte { get; set; }
    public string? Error { get; set; }
    public string? EstadoLuz { get; set; }
}

public class LecturaAmbiental
{
    public long Id { get; set; }

    public int AcuarioId { get; set; }
    public Acuario Acuario { get; set; } = null!;

    public DateTime Fecha { get; set; }
    public decimal Temperatura { get; set; }
    public decimal Humedad { get; set; }
}

public class FuncionAgente
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Version { get; set; }
    public string Estado { get; set; } = "";
    public int IntervaloMinutos { get; set; }
    public DateTime? ProximaEjecucion { get; set; }
    public string? UltimoResultado { get; set; }
}

public class Sincronizacion
{
    public int Id { get; set; }

    /// <summary>"Mi Pyme Store" u "Odoo".</summary>
    public string Plataforma { get; set; } = "";
    public DateTime Fecha { get; set; }

    /// <summary>"Automática" o "Manual".</summary>
    public string Tipo { get; set; } = "";
    public string Entidad { get; set; } = "";
    public int Procesados { get; set; }
    public int Errores { get; set; }
    public string Resultado { get; set; } = "";

    public List<ErrorSincronizacion> DetalleErrores { get; set; } = [];
}

public class ErrorSincronizacion
{
    public int Id { get; set; }

    public int? SincronizacionId { get; set; }
    public Sincronizacion? Sincronizacion { get; set; }

    public string Plataforma { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Entidad { get; set; } = "";
    public string IdOrigen { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public string Estado { get; set; } = "";
}
