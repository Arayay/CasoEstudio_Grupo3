namespace Cfarm.Web.Models;

// Entidades del módulo 9 · Gestión de usuarios (GDU-001 a GDU-007) para el prototipo en memoria.
// Siguen los atributos de USUARIO, ROL, ROL_PERMISO, TOKEN_RECUPERACION y BITACORA_AUDITORIA.

/// <summary>USUARIO. La contraseña solo se guarda como hash (RNF-010).</summary>
public class Usuario
{
    public int Id { get; init; }
    public string NombreUsuario { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";
    public DateOnly? FechaNacimiento { get; set; }
    public string? FotoRuta { get; set; }

    /// <summary>ID_ROL. Nulo en una cuenta registrada por el propio usuario que aún no aprueba el administrador.</summary>
    public int? RolId { get; set; }

    public bool Activo { get; set; }
    public string ClaveHash { get; set; } = "";
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public DateTime FechaCreacion { get; init; } = DateTime.Now;

    /// <summary>Cambia cuando cambian la contraseña, el rol o el estado; invalida las sesiones abiertas.</summary>
    public string SelloSeguridad { get; set; } = Guid.NewGuid().ToString("N");

    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
    public bool Pendiente => RolId is null;
    public bool Bloqueado => BloqueadoHasta is DateTime b && b > DateTime.Now;

    public string Iniciales =>
        string.Concat(new[] { Nombre, Apellido }.Where(s => s.Length > 0).Select(s => char.ToUpperInvariant(s[0])));
}

/// <summary>ROL con sus permisos (ROL_PERMISO).</summary>
public class Rol
{
    public int Id { get; init; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool Activo { get; set; } = true;

    /// <summary>Roles definidos en el DN01: no se pueden eliminar.</summary>
    public bool EsSistema { get; init; }

    public HashSet<string> Permisos { get; set; } = [];
}

/// <summary>TOKEN_RECUPERACION (GDU-005). Se guarda el hash del token, nunca el token.</summary>
public class TokenRecuperacion
{
    public int Id { get; init; }
    public int UsuarioId { get; init; }
    public string TokenHash { get; init; } = "";
    public DateTime FechaCreacion { get; init; }
    public DateTime FechaExpiracion { get; init; }
    public string Estado { get; set; } = "Vigente"; // Vigente, Usado, Anulado
}

/// <summary>BITACORA_AUDITORIA (PRO-019, INV-029 y cambios de seguridad).</summary>
public record RegistroBitacora(int Id, DateTime FechaHora, int? UsuarioId, string Usuario, string Modulo, string Accion,
    string Tabla, string IdRegistro, string IdOperacion, string Detalle);
