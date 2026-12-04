using System.Security.Cryptography;
using System.Text;
using Cfarm.Data;
using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

public enum ResultadoLogin { Exito, Invalido, Bloqueado, Inactivo, Pendiente }

/// <summary>Nombres de módulo que se guardan en BITACORA_AUDITORIA.MODULO.</summary>
public static class ModuloBitacora
{
    public const string Produccion = "Producción de plantas acuáticas";
    public const string Inventario = "Inventario, compras, proveedores y lotes";
    public const string Ventas = "Ventas y pedidos";
    public const string Clientes = "Clientes y mayoristas";
    public const string Facturacion = "Facturación y pagos";
    public const string Logistica = "Logística y entregas";
    public const string Seguridad = "Gestión de usuarios";
    public const string Core = "IA y Acuarios";
    public const string Integraciones = "Integraciones";
}

/// <summary>Módulo 9 · Gestión de usuarios: cuentas, roles, permisos, recuperación de contraseña y bitácora.</summary>
public partial class DatosDemo
{
    /// <summary>RNF-003: intentos fallidos antes del bloqueo temporal y duración del bloqueo.</summary>
    public const int MaxIntentos = 5;
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan VigenciaToken = TimeSpan.FromMinutes(30);

    public List<Usuario> Usuarios { get; private set; } = [];
    public List<Rol> RolesSistema { get; private set; } = [];
    public List<TokenRecuperacion> Tokens { get; } = [];
    public List<RegistroBitacora> Bitacora { get; } = [];

    private void SembrarSeguridad(DateTime ahora)
    {
        var descripciones = new Dictionary<string, string>
        {
            [Roles.Administrador] = "Gestiona catálogos, usuarios, roles y permisos, el agente de IA, las integraciones y los reportes. Único que anula ventas, programa entregas y configura comisiones.",
            [Roles.Colaborador] = "Registra producción, inventario, ventas, pedidos y clientes, y consulta entregas. No ve costos ni hace ajustes por conteo.",
            [Roles.Vendedor] = "Registra ventas, pedidos y reservas, atiende clientes y mayoristas, consulta existencias y listas de precios.",
            [Roles.Repartidor] = "Consulta las entregas que tiene asignadas y actualiza su estado.",
            [Roles.EncargadoInventario] = "Consulta los movimientos de un producto para rastrear entradas y salidas.",
            [Roles.Facturacion] = "Genera y consulta facturas electrónicas y registra los pagos recibidos.",
            [Roles.Financiero] = "Consulta cuentas por cobrar, gestiona ventas a crédito y liquida comisiones."
        };
        var id = 1;
        RolesSistema = descripciones
            .Select(d => new Rol { Id = id++, Nombre = d.Key, Descripcion = d.Value, EsSistema = true, Permisos = Permisos.Iniciales(d.Key) })
            .ToList();

        int R(string nombre) => RolesSistema.First(r => r.Nombre == nombre).Id;

        // Todas las cuentas de demostración usan la contraseña "Cfarm2026!" (solo se guarda su hash).
        var hash = ClaveSegura.Cifrar("Cfarm2026!");
        Usuario U(int i, string usuario, string nombre, string apellido, string tel, DateOnly nac, int? rol, bool activo, DateTime? acceso) =>
            new()
            {
                Id = i, NombreUsuario = usuario, Nombre = nombre, Apellido = apellido, Telefono = tel,
                Correo = $"{usuario}@cfarm.demo", FechaNacimiento = nac, RolId = rol, Activo = activo,
                ClaveHash = hash, UltimoAcceso = acceso, FechaCreacion = ahora.AddDays(-120 + i)
            };

        Usuarios =
        [
            U(1, "admin", "Ana", "Rodríguez", "8800-1001", new(1988, 3, 14), R(Roles.Administrador), true, ahora.AddMinutes(-20)),
            U(2, "colaborador", "Carlos", "Jiménez", "8800-1002", new(1995, 7, 2), R(Roles.Colaborador), true, ahora.AddHours(-3)),
            U(3, "vendedor", "Valeria", "Solís", "8800-1003", new(1998, 11, 23), R(Roles.Vendedor), true, ahora.AddHours(-1)),
            U(4, "repartidor", "Diego", "Mora", "8800-1004", new(1993, 1, 9), R(Roles.Repartidor), true, ahora.AddDays(-1)),
            U(5, "inventario", "Irene", "Castro", "8800-1005", new(1990, 5, 30), R(Roles.EncargadoInventario), true, ahora.AddDays(-2)),
            U(6, "facturacion", "Fernando", "Vargas", "8800-1006", new(1987, 9, 17), R(Roles.Facturacion), true, ahora.AddHours(-5)),
            U(7, "financiero", "Laura", "Quesada", "8800-1007", new(1985, 12, 4), R(Roles.Financiero), true, ahora.AddDays(-3)),
            U(8, "vendedor2", "Mario", "Brenes", "8800-1008", new(1996, 4, 21), R(Roles.Vendedor), false, ahora.AddDays(-40)),
            U(9, "repartidor2", "Andrés", "Salas", "8800-1009", new(1999, 8, 12), R(Roles.Repartidor), true, ahora.AddDays(-2)),
            // Cuenta creada desde "Crear cuenta" que espera la aprobación del administrador.
            U(10, "kchaves", "Karla", "Chaves", "8800-1010", new(2000, 2, 28), null, false, null)
        ];

        // Bitácora inicial de producción e inventario (PRO-019, INV-029).
        void B(DateTime f, int uid, string modulo, string accion, string tabla, string idReg, string detalle) =>
            Bitacora.Add(new(Bitacora.Count + 1, f, uid, Usuarios.First(u => u.Id == uid).NombreUsuario, modulo, accion, tabla, idReg,
                $"OP-{f:yyyyMMdd}-{Bitacora.Count + 1:0000}", detalle));

        B(ahora.AddDays(-20), 1, ModuloBitacora.Inventario, "INSERT", "RECEPCION", "REC-0039", "Recepción de OC-0044: 48 unidades de ALI-001 en Bodega");
        B(ahora.AddDays(-15), 2, ModuloBitacora.Produccion, "INSERT", "COSECHA", "COS-0021", "Ingreso de cosecha de CUL-2026-031: 30 unidades");
        B(ahora.AddDays(-14), 1, ModuloBitacora.Inventario, "INSERT", "ORDEN_COMPRA", "OC-0045", "Orden de compra a Acuarios del Pacífico S.A.");
        B(ahora.AddDays(-12), 1, ModuloBitacora.Inventario, "INSERT", "RECEPCION", "REC-0041", "Recepción de OC-0045: 150 unidades de PEZ-001");
        B(ahora.AddDays(-10), 2, ModuloBitacora.Produccion, "INSERT", "COSECHA", "COS-0022", "Ingreso de cosecha de CUL-2026-036: 15 unidades");
        B(ahora.AddDays(-9), 2, ModuloBitacora.Inventario, "INSERT", "TRASLADO", "TRA-0017", "Traslado interno de PEZ-001, 10 unidades");
        B(ahora.AddDays(-7), 2, ModuloBitacora.Produccion, "UPDATE", "CULTIVO", "CUL-2026-031", "Etapa: Crecimiento → Listo para venta");
        B(ahora.AddDays(-6), 1, ModuloBitacora.Inventario, "INSERT", "ORDEN_COMPRA", "OC-0046", "Orden de compra a Importadora AquaTrop");
        B(ahora.AddDays(-6), 2, ModuloBitacora.Inventario, "INSERT", "PERDIDA", "PER-0102", "Pérdida de 5 unidades de PEZ-001");
        B(ahora.AddDays(-5), 2, ModuloBitacora.Produccion, "INSERT", "PERDIDA_CULTIVO", "CUL-2026-036", "Registro de pérdida: 7 unidades");
        B(ahora.AddDays(-4), 1, ModuloBitacora.Produccion, "UPDATE", "CULTIVO", "CUL-2026-028", "Estado: En proceso → Cancelado");
        B(ahora.AddDays(-4), 2, ModuloBitacora.Produccion, "INSERT", "CULTIVO", "CUL-2026-039", "Cultivo de Alternanthera, 30 unidades");
        B(ahora.AddDays(-2), 1, ModuloBitacora.Inventario, "UPDATE", "EXISTENCIA", "AJU-0008", "Ajuste por conteo de PEZ-001: −3 unidades");
        B(ahora.AddDays(-2), 1, ModuloBitacora.Inventario, "INSERT", "ORDEN_COMPRA", "OC-0047", "Orden de compra a Distribuidora Peces CR");
        B(ahora.AddDays(-1), 1, ModuloBitacora.Inventario, "UPDATE", "ORDEN_COMPRA", "OC-0048", "Estado: Enviada → Cancelada");
        B(ahora.AddHours(-6), 2, ModuloBitacora.Produccion, "UPDATE", "CULTIVO", "CUL-2026-038", "Etapa: Plantado → Enraizamiento");
    }

    // ---------- Consultas de seguridad ----------

    public Usuario? BuscarUsuario(int id) => Usuarios.FirstOrDefault(u => u.Id == id);

    public Rol? BuscarRol(int? id) => id is null ? null : RolesSistema.FirstOrDefault(r => r.Id == id);

    public string NombreRol(Usuario u) => BuscarRol(u.RolId)?.Nombre ?? "Pendiente de aprobación";

    /// <summary>RNF-002: el usuario debe estar activo, con un rol activo que tenga el permiso.</summary>
    public bool TienePermiso(int usuarioId, string permiso)
    {
        var u = BuscarUsuario(usuarioId);
        if (u is not { Activo: true } || u.Bloqueado) return false;
        var rol = BuscarRol(u.RolId);
        return rol is { Activo: true } && rol.Permisos.Contains(permiso);
    }

    public bool ExisteCorreo(string correo, int? excluirId = null) =>
        Usuarios.Any(u => u.Id != excluirId && string.Equals(u.Correo.Trim(), correo.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool ExisteNombreUsuario(string nombre, int? excluirId = null) =>
        Usuarios.Any(u => u.Id != excluirId && string.Equals(u.NombreUsuario.Trim(), nombre.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool ExisteNombreRol(string nombre, int? excluirId = null) =>
        RolesSistema.Any(r => r.Id != excluirId && string.Equals(r.Nombre.Trim(), nombre.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>Cuentas activas que pueden administrar usuarios; nunca debe quedar en cero.</summary>
    private int AdministradoresActivos(int? excluirId = null) =>
        Usuarios.Count(u => u.Id != excluirId && u.Activo && BuscarRol(u.RolId) is { Activo: true } r && r.Permisos.Contains(Permisos.SegUsuarios));

    // ---------- GDU-004: inicio de sesión ----------

    public ResultadoLogin IniciarSesion(string usuarioOCorreo, string clave, out Usuario? usuario)
    {
        lock (_bloqueo)
        {
            var dato = usuarioOCorreo.Trim();
            usuario = Usuarios.FirstOrDefault(u =>
                string.Equals(u.NombreUsuario, dato, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(u.Correo, dato, StringComparison.OrdinalIgnoreCase));

            if (usuario is null) return ResultadoLogin.Invalido;
            if (usuario.Bloqueado) return ResultadoLogin.Bloqueado;

            if (!ClaveSegura.Verificar(clave, usuario.ClaveHash))
            {
                usuario.IntentosFallidos++;
                if (usuario.IntentosFallidos >= MaxIntentos)
                {
                    usuario.IntentosFallidos = 0;
                    usuario.BloqueadoHasta = DateTime.Now.Add(DuracionBloqueo);
                    AnotarBitacora(usuario.Id, usuario.NombreUsuario, ModuloBitacora.Seguridad, "BLOQUEO", "USUARIO", usuario.Id.ToString(),
                        $"Cuenta bloqueada {DuracionBloqueo.TotalMinutes} minutos por {MaxIntentos} intentos fallidos");
                    return ResultadoLogin.Bloqueado;
                }
                return ResultadoLogin.Invalido;
            }

            if (usuario.Pendiente) return ResultadoLogin.Pendiente;
            if (!usuario.Activo || BuscarRol(usuario.RolId) is not { Activo: true }) return ResultadoLogin.Inactivo;

            usuario.IntentosFallidos = 0;
            usuario.BloqueadoHasta = null;
            usuario.UltimoAcceso = DateTime.Now;
            return ResultadoLogin.Exito;
        }
    }

    // ---------- Registro de cuenta (por el propio usuario) ----------

    public Usuario RegistrarCuenta(CuentaNuevaForm f)
    {
        lock (_bloqueo)
        {
            var u = new Usuario
            {
                Id = Usuarios.Max(x => x.Id) + 1,
                Nombre = f.Nombre.Trim(), Apellido = f.Apellido.Trim(), Telefono = f.Telefono.Trim(),
                Correo = f.Correo.Trim().ToLowerInvariant(), NombreUsuario = f.NombreUsuario.Trim().ToLowerInvariant(),
                FechaNacimiento = f.FechaNacimiento is DateTime d ? DateOnly.FromDateTime(d) : null,
                ClaveHash = ClaveSegura.Cifrar(f.Clave), RolId = null, Activo = false
            };
            Usuarios.Add(u);
            AnotarBitacora(u.Id, u.NombreUsuario, ModuloBitacora.Seguridad, "INSERT", "USUARIO", u.Id.ToString(), "Cuenta creada por el usuario; pendiente de aprobación");
            return u;
        }
    }

    // ---------- GDU-001, GDU-002, GDU-003: administración de usuarios ----------

    public Usuario CrearUsuario(UsuarioForm f, string? fotoRuta, Usuario actor)
    {
        lock (_bloqueo)
        {
            var u = new Usuario
            {
                Id = Usuarios.Max(x => x.Id) + 1,
                Nombre = f.Nombre.Trim(), Apellido = f.Apellido.Trim(), Telefono = f.Telefono.Trim(),
                Correo = f.Correo.Trim().ToLowerInvariant(), NombreUsuario = f.NombreUsuario.Trim().ToLowerInvariant(),
                FechaNacimiento = f.FechaNacimiento is DateTime d ? DateOnly.FromDateTime(d) : null,
                RolId = f.RolId, Activo = f.Activo, FotoRuta = fotoRuta,
                ClaveHash = ClaveSegura.Cifrar(f.Clave!)
            };
            Usuarios.Add(u);
            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "INSERT", "USUARIO", u.Id.ToString(),
                $"Usuario {u.NombreUsuario} con rol {NombreRol(u)}, {(u.Activo ? "activo" : "inactivo")}");
            return u;
        }
    }

    /// <summary>Devuelve un mensaje de error si la regla de negocio lo impide; null si se guardó.</summary>
    public string? ModificarUsuario(int id, UsuarioForm f, string? fotoRuta, bool quitarFoto, Usuario actor)
    {
        lock (_bloqueo)
        {
            var u = BuscarUsuario(id);
            if (u is null) return "El usuario no existe.";

            var cambiaRol = u.RolId != f.RolId;
            var cambiaEstado = u.Activo != f.Activo;
            if ((cambiaRol || cambiaEstado) && u.Id == actor.Id && (!f.Activo || !TendraPermisoSeguridad(f.RolId)))
                return "No puede quitarse a sí mismo el acceso a la administración de usuarios.";
            if (u.Activo && TendraPermisoSeguridad(u.RolId) && (!f.Activo || !TendraPermisoSeguridad(f.RolId)) && AdministradoresActivos(u.Id) == 0)
                return "Debe quedar al menos una cuenta activa que administre usuarios.";

            var cambios = new List<string>();
            void Cambio(string campo, string? antes, string? despues) { if (antes != despues) cambios.Add($"{campo}: {antes} → {despues}"); }
            Cambio("Nombre", u.NombreCompleto, $"{f.Nombre.Trim()} {f.Apellido.Trim()}");
            Cambio("Correo", u.Correo, f.Correo.Trim().ToLowerInvariant());
            Cambio("Usuario", u.NombreUsuario, f.NombreUsuario.Trim().ToLowerInvariant());
            Cambio("Rol", NombreRol(u), BuscarRol(f.RolId)?.Nombre);
            Cambio("Estado", u.Activo ? "Activo" : "Inactivo", f.Activo ? "Activo" : "Inactivo");

            u.Nombre = f.Nombre.Trim();
            u.Apellido = f.Apellido.Trim();
            u.Telefono = f.Telefono.Trim();
            u.Correo = f.Correo.Trim().ToLowerInvariant();
            u.NombreUsuario = f.NombreUsuario.Trim().ToLowerInvariant();
            u.FechaNacimiento = f.FechaNacimiento is DateTime d ? DateOnly.FromDateTime(d) : null;
            u.RolId = f.RolId;
            u.Activo = f.Activo;
            if (fotoRuta is not null) u.FotoRuta = fotoRuta;
            else if (quitarFoto) u.FotoRuta = null;

            if (!string.IsNullOrEmpty(f.Clave))
            {
                u.ClaveHash = ClaveSegura.Cifrar(f.Clave);
                cambios.Add("Contraseña restablecida por el administrador");
            }
            if (cambiaRol || cambiaEstado || !string.IsNullOrEmpty(f.Clave))
            {
                u.SelloSeguridad = Guid.NewGuid().ToString("N");
                u.IntentosFallidos = 0;
                u.BloqueadoHasta = null;
            }

            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "UPDATE", "USUARIO", u.Id.ToString(),
                cambios.Count == 0 ? "Datos personales actualizados" : string.Join("; ", cambios));
            return null;
        }
    }

    public string? CambiarEstadoUsuario(int id, bool activo, Usuario actor)
    {
        lock (_bloqueo)
        {
            var u = BuscarUsuario(id);
            if (u is null) return "El usuario no existe.";
            if (activo && u.Pendiente) return "Asigne un rol a la cuenta antes de activarla.";
            if (!activo && u.Id == actor.Id) return "No puede desactivar su propia cuenta.";
            if (!activo && TendraPermisoSeguridad(u.RolId) && AdministradoresActivos(u.Id) == 0)
                return "Debe quedar al menos una cuenta activa que administre usuarios.";

            u.Activo = activo;
            u.SelloSeguridad = Guid.NewGuid().ToString("N");
            if (activo) { u.BloqueadoHasta = null; u.IntentosFallidos = 0; }
            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "UPDATE", "USUARIO", u.Id.ToString(),
                activo ? "Cuenta activada" : "Cuenta desactivada");
            return null;
        }
    }

    public string? DesbloquearUsuario(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var u = BuscarUsuario(id);
            if (u is null) return "El usuario no existe.";
            u.BloqueadoHasta = null;
            u.IntentosFallidos = 0;
            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "UPDATE", "USUARIO", u.Id.ToString(), "Bloqueo temporal levantado");
            return null;
        }
    }

    private bool TendraPermisoSeguridad(int? rolId) => BuscarRol(rolId) is { Activo: true } r && r.Permisos.Contains(Permisos.SegUsuarios);

    // ---------- GDU-006: roles y permisos ----------

    public Rol CrearRol(RolForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var rol = new Rol
            {
                Id = RolesSistema.Max(r => r.Id) + 1,
                Nombre = f.Nombre.Trim(), Descripcion = f.Descripcion.Trim(), Activo = f.Activo,
                Permisos = f.Permisos.Where(Permisos.Existe).ToHashSet()
            };
            RolesSistema.Add(rol);
            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "INSERT", "ROL", rol.Id.ToString(),
                $"Rol {rol.Nombre} con {rol.Permisos.Count} permisos");
            return rol;
        }
    }

    public string? ModificarRol(int id, RolForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var rol = BuscarRol(id);
            if (rol is null) return "El rol no existe.";
            var permisos = f.Permisos.Where(Permisos.Existe).ToHashSet();
            if (rol.Nombre == Roles.Administrador && (!f.Activo || !Permisos.Esenciales.All(permisos.Contains)))
                return "El rol Administrador debe seguir activo y conservar los permisos de usuarios y roles.";
            if (rol.Nombre == Roles.Administrador && f.Nombre.Trim() != rol.Nombre)
                return "El nombre del rol Administrador no se puede cambiar.";

            var agregados = permisos.Except(rol.Permisos).Count();
            var quitados = rol.Permisos.Except(permisos).Count();
            var cambiaAcceso = agregados + quitados > 0 || rol.Activo != f.Activo;

            rol.Nombre = f.Nombre.Trim();
            rol.Descripcion = f.Descripcion.Trim();
            rol.Activo = f.Activo;
            rol.Permisos = permisos;

            // Las sesiones abiertas con este rol toman los permisos nuevos en la siguiente solicitud.
            if (cambiaAcceso)
                foreach (var u in Usuarios.Where(u => u.RolId == rol.Id && !rol.Activo))
                    u.SelloSeguridad = Guid.NewGuid().ToString("N");

            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "UPDATE", "ROL", rol.Id.ToString(),
                $"Rol {rol.Nombre}: {agregados} permisos agregados, {quitados} quitados, {(rol.Activo ? "activo" : "inactivo")}");
            return null;
        }
    }

    public string? EliminarRol(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var rol = BuscarRol(id);
            if (rol is null) return "El rol no existe.";
            if (rol.EsSistema) return "Los roles definidos en el DN01 no se eliminan; puede desactivarlos.";
            if (Usuarios.Any(u => u.RolId == id)) return "El rol tiene usuarios asignados. Cámbielos de rol antes de eliminarlo.";
            RolesSistema.Remove(rol);
            AnotarBitacora(actor.Id, actor.NombreUsuario, ModuloBitacora.Seguridad, "DELETE", "ROL", rol.Id.ToString(), $"Rol {rol.Nombre} eliminado");
            return null;
        }
    }

    // ---------- GDU-005: recuperación de contraseña ----------

    /// <summary>Genera un token de uso único y devuelve el token en claro (solo para el enlace del correo).</summary>
    public (Usuario Usuario, string Token)? GenerarTokenRecuperacion(string correo)
    {
        lock (_bloqueo)
        {
            var u = Usuarios.FirstOrDefault(x => string.Equals(x.Correo, correo.Trim(), StringComparison.OrdinalIgnoreCase));
            if (u is not { Activo: true }) return null;

            foreach (var t in Tokens.Where(t => t.UsuarioId == u.Id && t.Estado == "Vigente")) t.Estado = "Anulado";

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            Tokens.Add(new TokenRecuperacion
            {
                Id = Tokens.Count + 1, UsuarioId = u.Id, TokenHash = HashToken(token),
                FechaCreacion = DateTime.Now, FechaExpiracion = DateTime.Now.Add(VigenciaToken)
            });
            AnotarBitacora(u.Id, u.NombreUsuario, ModuloBitacora.Seguridad, "INSERT", "TOKEN_RECUPERACION", u.Id.ToString(), "Solicitud de recuperación de contraseña");
            return (u, token);
        }
    }

    public Usuario? ValidarTokenRecuperacion(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var hash = HashToken(token);
        var t = Tokens.FirstOrDefault(x => x.TokenHash == hash);
        if (t is null || t.Estado != "Vigente" || t.FechaExpiracion < DateTime.Now) return null;
        return BuscarUsuario(t.UsuarioId) is { Activo: true } u ? u : null;
    }

    public bool RestablecerClave(string token, string nuevaClave)
    {
        lock (_bloqueo)
        {
            var u = ValidarTokenRecuperacion(token);
            if (u is null) return false;
            var hash = HashToken(token);
            Tokens.First(x => x.TokenHash == hash).Estado = "Usado";
            u.ClaveHash = ClaveSegura.Cifrar(nuevaClave);
            u.SelloSeguridad = Guid.NewGuid().ToString("N");
            u.IntentosFallidos = 0;
            u.BloqueadoHasta = null;
            AnotarBitacora(u.Id, u.NombreUsuario, ModuloBitacora.Seguridad, "UPDATE", "USUARIO", u.Id.ToString(), "Contraseña restablecida con enlace de recuperación");
            return true;
        }
    }

    private static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    // ---------- Bitácora ----------

    public RegistroBitacora AnotarBitacora(int? usuarioId, string usuario, string modulo, string accion, string tabla, string idRegistro, string detalle)
    {
        lock (Bitacora)
        {
            var id = Bitacora.Count == 0 ? 1 : Bitacora.Max(b => b.Id) + 1;
            var ahora = DateTime.Now;
            var r = new RegistroBitacora(id, ahora, usuarioId, usuario, modulo, accion, tabla, idRegistro, $"OP-{ahora:yyyyMMdd}-{id:0000}", detalle);
            Bitacora.Add(r);
            return r;
        }
    }
}
