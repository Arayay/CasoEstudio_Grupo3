namespace Cfarm.Data.Entidades;

// Módulo 2 · Producción de plantas acuáticas (esquema "pro").

public class Especie
{
    public int Id { get; set; }
    public string NombreCientifico { get; set; } = "";
    public string NombreComun { get; set; } = "";
    public int DiasEstimados { get; set; }
    public bool Activa { get; set; } = true;
}

public class EspacioProduccion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public bool Activo { get; set; } = true;
}

public class Cultivo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";

    public int EspecieId { get; set; }
    public Especie Especie { get; set; } = null!;

    public int EspacioId { get; set; }
    public EspacioProduccion Espacio { get; set; } = null!;

    /// <summary>"Única" o "Continua".</summary>
    public string TipoProduccion { get; set; } = "";
    public int CantidadPlantada { get; set; }
    public int Perdidas { get; set; }
    public int Cosechadas { get; set; }

    /// <summary>Unidades cosechadas que ya ingresaron al inventario.</summary>
    public int Ingresadas { get; set; }
    public string Etapa { get; set; } = "";
    public DateOnly FechaInicio { get; set; }
    public string Estado { get; set; } = "";

    public int PendientesDeIngreso => Cosechadas - Ingresadas;
}
