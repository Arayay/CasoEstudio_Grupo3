using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Cfarm.Web.Infrastructure;

namespace Cfarm.Web.Models;

/// <summary>Política de contraseñas: 8 a 64 caracteres con mayúscula, minúscula, número y símbolo.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ClaveSeguraAttribute : ValidationAttribute
{
    public const string Regla = "Mínimo 8 caracteres, con al menos una mayúscula, una minúscula, un número y un símbolo.";

    public override bool IsValid(object? value) =>
        value is not string s || s.Length == 0 || EsValida(s);

    public static bool EsValida(string s) =>
        s.Length is >= 8 and <= 64 && s.Any(char.IsUpper) && s.Any(char.IsLower) && s.Any(char.IsDigit) && s.Any(c => !char.IsLetterOrDigit(c));

    public override string FormatErrorMessage(string name) => Regla;
}

/// <summary>Formatos compartidos por el registro de cuenta y la administración de usuarios.</summary>
public static partial class FormatoUsuario
{
    public const string PatronNombre = @"^[\p{L}][\p{L} '\-]{1,59}$";
    public const string PatronTelefono = @"^[0-9]{4}-?[0-9]{4}$";
    public const string PatronUsuario = @"^[a-zA-Z0-9._]{4,30}$";

    /// <summary>Valida la fecha de nacimiento: entre 15 y 100 años.</summary>
    public static string? ValidarNacimiento(DateTime? fecha)
    {
        if (fecha is null) return null;
        var hoy = DateTime.Today;
        if (fecha > hoy.AddYears(-15)) return "La persona debe tener al menos 15 años";
        if (fecha < hoy.AddYears(-100)) return "Revise la fecha de nacimiento";
        return null;
    }
}

/// <summary>Datos personales comunes de USUARIO.</summary>
public abstract class DatosPersonalesForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(FormatoUsuario.PatronNombre, ErrorMessage = "Use solo letras (2 a 60)")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(FormatoUsuario.PatronNombre, ErrorMessage = "Use solo letras (2 a 60)")]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(FormatoUsuario.PatronTelefono, ErrorMessage = "Formato 8888-8888")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
    [Display(Name = "Correo")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [RegularExpression(FormatoUsuario.PatronUsuario, ErrorMessage = "4 a 30 caracteres: letras, números, punto o guion bajo")]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime? FechaNacimiento { get; set; }
}

/// <summary>Crear cuenta desde la pantalla de inicio de sesión. Queda pendiente de aprobación.</summary>
public class CuentaNuevaForm : DatosPersonalesForm
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [ClaveSegura]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarClave { get; set; } = "";
}

/// <summary>GDU-001 y GDU-002. La contraseña es obligatoria solo al crear.</summary>
public class UsuarioForm : DatosPersonalesForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Seleccione un rol")]
    [Display(Name = "Rol")]
    public int? RolId { get; set; }

    [Display(Name = "Cuenta activa")]
    public bool Activo { get; set; } = true;

    [ClaveSegura]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string? Clave { get; set; }

    [Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmarClave { get; set; }

    [Display(Name = "Fotografía")]
    public IFormFile? Foto { get; set; }

    public bool QuitarFoto { get; set; }

    /// <summary>Solo para mostrar la foto actual al modificar.</summary>
    public string? FotoActual { get; set; }

    public static UsuarioForm Desde(Usuario u) => new()
    {
        Id = u.Id, Nombre = u.Nombre, Apellido = u.Apellido, Telefono = u.Telefono, Correo = u.Correo,
        NombreUsuario = u.NombreUsuario, FechaNacimiento = u.FechaNacimiento?.ToDateTime(TimeOnly.MinValue),
        RolId = u.RolId, Activo = u.Activo || u.Pendiente, FotoActual = u.FotoRuta
    };
}

/// <summary>GDU-006.</summary>
public class RolForm
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Entre 3 y 50 caracteres")]
    [Display(Name = "Nombre del rol")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = "";

    [Display(Name = "Rol activo")]
    public bool Activo { get; set; } = true;

    public List<string> Permisos { get; set; } = [];

    public bool EsSistema { get; set; }

    public static RolForm Desde(Rol r) => new()
    {
        Id = r.Id, Nombre = r.Nombre, Descripcion = r.Descripcion, Activo = r.Activo, Permisos = r.Permisos.ToList(), EsSistema = r.EsSistema
    };
}

/// <summary>GDU-005: nueva contraseña desde el enlace del correo.</summary>
public class RestablecerClaveForm
{
    public string Token { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [ClaveSegura]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string Clave { get; set; } = "";

    [Required(ErrorMessage = "Campo obligatorio")]
    [Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarClave { get; set; } = "";
}

/// <summary>Filtros de PRO-019, INV-029 y la bitácora de seguridad.</summary>
public class FiltroBitacora
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int? UsuarioId { get; set; }
    public string? Accion { get; set; }
    public string? Tabla { get; set; }
    public string? IdRegistro { get; set; }
    public int Pagina { get; set; } = 1;
}

public record BitacoraVM(string Titulo, string Migas, string Modulo, FiltroBitacora Filtro, IReadOnlyList<RegistroBitacora> Registros,
    int Total, int Paginas, IReadOnlyList<Usuario> Usuarios, IReadOnlyList<string> Acciones, IReadOnlyList<string> Tablas, string? Error);

public record UsuarioFilaVM(Usuario Usuario, string Rol);

public record UsuariosVM(IReadOnlyList<UsuarioFilaVM> Filas, IReadOnlyList<Rol> Roles, string? Texto, int? RolId, string? Estado, int Pendientes);

public record RolFilaVM(Rol Rol, int Usuarios);
