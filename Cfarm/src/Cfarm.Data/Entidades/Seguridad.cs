namespace Cfarm.Data.Entidades;

// Módulo 9 · Usuarios, roles y seguridad (esquema "seg").

public class Rol
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";

    public List<Usuario> Usuarios { get; set; } = [];
}

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string Correo { get; set; } = "";

    /// <summary>Contraseña cifrada con PBKDF2 (nunca se guarda en texto plano).</summary>
    public string ClaveHash { get; set; } = "";

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;

    public bool Activo { get; set; } = true;
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public DateTime FechaCreacion { get; set; }
}
