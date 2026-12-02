using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

/// <summary>
/// Datos de demostración en memoria para el prototipo de la capa de presentación.
/// Hace el papel de los servicios de aplicación: en el sistema real, los controladores llamarán
/// a servicios que aplican las reglas del negocio y usan Entity Framework Core 10 sobre SQL Server.
/// Los cambios (productos o cultivos nuevos) se pierden al reiniciar la aplicación.
/// </summary>
public class DatosDemo
{
    /// <summary>Contraseña común de los usuarios de demostración (ver README). Solo para el prototipo.</summary>
    private const string ClaveDemo = "Cfarm2026!";

    private readonly object _bloqueo = new();

    public List<Usuario> Usuarios { get; }
    public List<Rol> RolesSistema { get; }
    public List<Producto> Productos { get; }
    public List<Existencia> Existencias { get; }
    public List<MovimientoInventario> Movimientos { get; }
    public List<OrdenCompra> OrdenesCompra { get; }
    public List<Especie> Especies { get; }
    public List<EspacioProduccion> Espacios { get; }
    public List<Cultivo> Cultivos { get; }
    public List<Acuario> Acuarios { get; }
    public List<LecturaAmbiental> Lecturas { get; } = [];
    public List<Dispositivo> Dispositivos { get; }
    public List<FuncionAgente> FuncionesAgente { get; }
    public List<Cliente> Clientes { get; }
    public List<Venta> Ventas { get; }
    public List<Pedido> Pedidos { get; }
    public List<Entrega> Entregas { get; }
    public List<Factura> Facturas { get; }
    public List<Comision> Comisiones { get; }
    public List<Sincronizacion> Sincronizaciones { get; }
    public List<ErrorSincronizacion> ErroresSincronizacion { get; }

    public DatosDemo()
    {
        var hoy = DateTime.Today;
        var ahora = DateTime.Now;
        var hoyD = DateOnly.FromDateTime(hoy);

        Usuarios =
        [
            new(1, "admin", "Ana Rodríguez", "admin@cfarm.demo", Roles.Administrador, true, ahora.AddMinutes(-20)),
            new(2, "colaborador", "Carlos Jiménez", "colaborador@cfarm.demo", Roles.Colaborador, true, ahora.AddHours(-3)),
            new(3, "vendedor", "Valeria Solís", "vendedor@cfarm.demo", Roles.Vendedor, true, ahora.AddHours(-1)),
            new(4, "repartidor", "Diego Mora", "repartidor@cfarm.demo", Roles.Repartidor, true, ahora.AddDays(-1)),
            new(5, "inventario", "Irene Castro", "inventario@cfarm.demo", Roles.EncargadoInventario, true, ahora.AddDays(-2)),
            new(6, "facturacion", "Fernando Vargas", "facturacion@cfarm.demo", Roles.Facturacion, true, ahora.AddHours(-5)),
            new(7, "financiero", "Laura Quesada", "financiero@cfarm.demo", Roles.Financiero, true, ahora.AddDays(-3)),
            new(8, "vendedor2", "Mario Brenes", "vendedor2@cfarm.demo", Roles.Vendedor, false, ahora.AddDays(-40))
        ];

        RolesSistema =
        [
            new(Roles.Administrador, "Gestiona catálogos, usuarios, roles y permisos, el agente de IA, las integraciones y los reportes. Único que anula ventas, programa entregas y configura comisiones."),
            new(Roles.Colaborador, "Registra producción, inventario, ventas, pedidos y clientes, y consulta entregas. No ve costos ni hace ajustes por conteo."),
            new(Roles.Vendedor, "Registra ventas, pedidos y reservas, atiende clientes y mayoristas, consulta existencias y listas de precios."),
            new(Roles.Repartidor, "Consulta las entregas que tiene asignadas y actualiza su estado."),
            new(Roles.EncargadoInventario, "Consulta los movimientos de un producto para rastrear entradas y salidas."),
            new(Roles.Facturacion, "Genera y consulta facturas electrónicas y registra los pagos recibidos."),
            new(Roles.Financiero, "Consulta cuentas por cobrar, gestiona ventas a crédito y liquida comisiones.")
        ];

        Productos =
        [
            // Nombres y precios de venta tomados del catálogo de cfarmcr.com; los costos son supuestos.
            new(1, "PEZ-001", "Pez Ancistrus", "Peces", 2000, 950, true),
            new(2, "PEZ-002", "Pez Ángel Glow M", "Peces", 5000, 2300, true),
            new(3, "PEZ-003", "Locha cara de caballo", "Peces", 3500, 1600, true),
            new(4, "CAM-001", "Neocaridina azul", "Invertebrados", 2500, 1100, true),
            new(5, "PLA-001", "Anubias barteri", "Plantas", 5000, 1300, true),
            new(6, "PLA-002", "Bacopa caroliniana", "Plantas", 1250, 300, true),
            new(7, "PLA-003", "Hydrocotyle tripartita", "Plantas", 3000, 800, true),
            new(8, "PLA-004", "Alternanthera reineckii", "Plantas", 1250, 320, true),
            new(9, "ALI-001", "Sera Vipachips wafers 100 ml (37 g)", "Alimentos", 6250, 3900, true),
            new(10, "FIL-001", "Filtro externo canister en acero 304, 24 L", "Filtración", 474_100, 310_000, true),
            new(11, "ILU-001", "Week Aqua M300PRO-K lámpara LED RGB+UV 1500 lm", "Iluminación", 75_300, 47_000, true),
            new(12, "ADI-001", "Aquas acondicionador de agua 100 ml", "Aditivos", 4000, 2200, true),
            new(13, "HAR-001", "Sustrato orgánico Aqua Soil 1-4 mm, 3 L", "Hardscape", 12_700, 7600, false)
        ];

        Existencias =
        [
            new(1, "Estanque A1", 120, 20),
            new(2, "Estanque A2", 60, 10),
            new(3, "Estanque B1", 15, 3),
            new(4, "Estanque B2", 8, 8),
            new(5, "Área de venta", 40, 5),
            new(6, "Área de venta", 25, 0),
            new(7, "Área de venta", 12, 4),
            new(8, "Área de venta", 4, 6),
            new(9, "Bodega", 36, 0),
            new(10, "Bodega", 7, 1),
            new(11, "Bodega", 3, 0),
            new(12, "Bodega", 22, 2)
        ];

        Movimientos =
        [
            new(ahora.AddDays(-12), 1, "Entrada por recepción", 150, "Estanque A1", "REC-0041", "admin"),
            new(ahora.AddDays(-9), 1, "Traslado (salida)", -10, "Estanque A1", "TRA-0017", "colaborador"),
            new(ahora.AddDays(-9), 1, "Traslado (entrada)", 10, "Estanque A1", "TRA-0017", "colaborador"),
            new(ahora.AddDays(-6), 1, "Pérdida", -5, "Estanque A1", "PER-0102", "colaborador"),
            new(ahora.AddDays(-4), 1, "Salida por venta", -12, "Estanque A1", "V-000231", "vendedor"),
            new(ahora.AddDays(-2), 1, "Ajuste por conteo", -3, "Estanque A1", "AJU-0008", "admin"),
            new(ahora.AddDays(-1), 1, "Salida por retiro de pedido", -10, "Estanque A1", "P-000118", "vendedor"),
            new(ahora.AddDays(-15), 5, "Ingreso de cosecha", 30, "Área de venta", "COS-0021", "colaborador"),
            new(ahora.AddDays(-7), 5, "Ingreso de cosecha", 20, "Área de venta", "COS-0024", "colaborador"),
            new(ahora.AddDays(-3), 5, "Salida por venta", -10, "Área de venta", "V-000236", "vendedor"),
            new(ahora.AddDays(-10), 8, "Ingreso de cosecha", 15, "Área de venta", "COS-0022", "colaborador"),
            new(ahora.AddDays(-5), 8, "Pérdida", -6, "Área de venta", "PER-0104", "colaborador"),
            new(ahora.AddDays(-2), 8, "Salida por venta", -5, "Área de venta", "V-000240", "vendedor"),
            new(ahora.AddDays(-20), 9, "Entrada por recepción", 48, "Bodega", "REC-0039", "admin"),
            new(ahora.AddDays(-8), 9, "Salida por venta", -12, "Bodega", "V-000228", "vendedor")
        ];

        OrdenesCompra =
        [
            new(1, "OC-0045", hoyD.AddDays(-14), "Acuarios del Pacífico S.A.", 4, 185_400, "Recibida"),
            new(2, "OC-0046", hoyD.AddDays(-6), "Importadora AquaTrop", 6, 412_750, "Parcial"),
            new(3, "OC-0047", hoyD.AddDays(-2), "Distribuidora Peces CR", 3, 96_300, "Enviada"),
            new(4, "OC-0048", hoyD.AddDays(-1), "Importadora AquaTrop", 2, 58_000, "Cancelada")
        ];

        Especies =
        [
            new(1, "Anubias barteri", "Anubias", 120, true),
            new(2, "Bacopa caroliniana", "Bacopa", 45, true),
            new(3, "Hydrocotyle tripartita", "Hydrocotyle", 60, true),
            new(4, "Alternanthera reineckii", "Alternanthera", 50, true),
            new(5, "Hottonia palustris", "Hottonia", 40, false)
        ];

        Espacios =
        [
            new(1, "Invernadero 1 · Mesa 1", "Mesa de cultivo", true),
            new(2, "Invernadero 1 · Mesa 2", "Mesa de cultivo", true),
            new(3, "Sala de propagación", "Propagación", true),
            new(4, "Pecera de cultivo emergido", "Pecera", true),
            new(5, "Invernadero 2 · Mesa 1", "Mesa de cultivo", false)
        ];

        Cultivos =
        [
            new(1, "CUL-2026-031", "Anubias", "Invernadero 1 · Mesa 1", "Continua", 80, 6, 50, 50, "Listo para venta", hoyD.AddDays(-150), "En proceso"),
            new(2, "CUL-2026-034", "Bacopa", "Invernadero 1 · Mesa 2", "Única", 60, 4, 0, 0, "Crecimiento", hoyD.AddDays(-55), "En proceso"),
            new(3, "CUL-2026-036", "Alternanthera", "Pecera de cultivo emergido", "Continua", 40, 7, 15, 15, "Listo para venta", hoyD.AddDays(-60), "En proceso"),
            new(4, "CUL-2026-038", "Hydrocotyle", "Sala de propagación", "Única", 50, 2, 0, 0, "Enraizamiento", hoyD.AddDays(-20), "En proceso"),
            new(5, "CUL-2026-039", "Alternanthera", "Invernadero 1 · Mesa 2", "Única", 30, 0, 0, 0, "Plantado", hoyD.AddDays(-4), "En proceso"),
            new(6, "CUL-2026-025", "Bacopa", "Invernadero 1 · Mesa 1", "Única", 45, 5, 40, 32, "Listo para venta", hoyD.AddDays(-120), "Finalizado"),
            new(7, "CUL-2026-028", "Hottonia", "Sala de propagación", "Única", 25, 25, 0, 0, "Enraizamiento", hoyD.AddDays(-90), "Cancelado")
        ];

        Acuarios =
        [
            new(1, "Exhibición principal", "Tienda", 22, 29, 55, 80),
            new(2, "Cuarentena", "Bodega", 22, 29, 55, 80),
            new(3, "Plantado 120 L", "Tienda", 22, 29, 55, 80),
            new(4, "Cría de camarones", "Invernadero 1", 22, 29, 55, 80)
        ];

        GenerarLecturas(ahora);

        Dispositivos =
        [
            new(1, 1, "Sensor MOES T-01", "Sensor MOES", true, ahora.AddMinutes(-4), null, null),
            new(2, 1, "Luminaria LED principal", "Luminaria", true, ahora.AddMinutes(-4), null, "Encendida"),
            new(3, 2, "Sensor MOES T-02", "Sensor MOES", true, ahora.AddMinutes(-6), null, null),
            new(4, 2, "Luminaria cuarentena", "Luminaria", true, ahora.AddMinutes(-6), null, "Apagada"),
            new(5, 3, "Sensor MOES T-03", "Sensor MOES", true, ahora.AddMinutes(-3), null, null),
            new(6, 3, "Luminaria plantado", "Luminaria", true, ahora.AddMinutes(-3), null, "Encendida"),
            new(7, 4, "Sensor MOES T-04", "Sensor MOES", false, ahora.AddHours(-3), "Sin respuesta de la aplicación del dispositivo", null),
            new(8, 4, "Luminaria cría", "Luminaria", true, ahora.AddMinutes(-8), null, "Encendida")
        ];

        FuncionesAgente =
        [
            new("COR-002", "Centralizar lecturas de temperatura y humedad (MOES)", 3, "Validada", 15, ahora.AddMinutes(11), "Exitosa"),
            new("COR-003", "Revisar conexión y errores de dispositivos", 2, "Validada", 30, ahora.AddMinutes(24), "Con advertencias"),
            new("COR-004", "Consolidar información por acuario", 1, "Validada", 60, ahora.AddMinutes(41), "Exitosa"),
            new("COR-005", "Identificar tendencias ambientales", 1, "No validada", 360, null, "Pendiente"),
            new("COR-006", "Centralizar estados de iluminación", 2, "Validada", 15, ahora.AddMinutes(9), "Exitosa")
        ];

        Clientes =
        [
            new(1, "1-1234-0567", "María Fernández", "8812-3344", "maria.f@correo.demo", "Detalle", null, 0, 0, 0, true),
            new(2, "3-101-456789", "Acuario El Arrecife S.A.", "2255-6677", "compras@arrecife.demo", "Mayorista", "Mayorista A", 15, 500_000, 125_400, true),
            new(3, "3-101-998877", "Mascotas Felices Ltda.", "2440-1122", "pedidos@mascotas.demo", "Mayorista", "Mayorista B", 10, 300_000, 0, true),
            new(4, "2-0456-0789", "José Ramírez", "8701-5566", "jose.r@correo.demo", "Detalle", null, 0, 0, 0, true),
            new(5, "1-0987-0654", "Sofía Alvarado", "8899-0011", "sofia.a@correo.demo", "Detalle", null, 0, 0, 0, true),
            new(6, "3-101-112233", "Pet Shop San Carlos", "2460-3344", "info@petsc.demo", "Mayorista", "Mayorista B", 10, 250_000, 86_900, true),
            new(7, "1-1111-2222", "Ricardo Ugalde", "8600-7788", "r.ugalde@correo.demo", "Detalle", null, 0, 0, 0, false)
        ];

        Ventas =
        [
            new(241, "V-000241", ahora.AddMinutes(-35), "María Fernández", "Valeria Solís", "Tienda física", "Tarjeta", 14_350, "Confirmada"),
            new(240, "V-000240", ahora.AddHours(-2), "José Ramírez", "Valeria Solís", "Tienda física", "Efectivo", 7_500, "Confirmada"),
            new(239, "V-000239", ahora.AddHours(-3), "Acuario El Arrecife S.A.", "Mario Brenes", "Odoo", "Crédito", 96_220, "Confirmada"),
            new(238, "V-000238", ahora.AddHours(-4), "Cliente de contado", "Carlos Jiménez", "Tienda física", "SINPE Móvil", 4_500, "Abierta"),
            new(237, "V-000237", ahora.AddDays(-1).AddHours(-1), "Sofía Alvarado", "Tienda virtual", "Mi Pyme Store", "Tarjeta", 22_800, "Confirmada"),
            new(236, "V-000236", ahora.AddDays(-1).AddHours(-3), "Pet Shop San Carlos", "Valeria Solís", "Teléfono", "Crédito", 86_900, "Confirmada"),
            new(235, "V-000235", ahora.AddDays(-2), "María Fernández", "Valeria Solís", "Tienda física", "Efectivo", 3_900, "Anulada"),
            new(234, "V-000234", ahora.AddDays(-3), "Mascotas Felices Ltda.", "Mario Brenes", "Odoo", "Transferencia", 154_000, "Confirmada"),
            new(233, "V-000233", ahora.AddDays(-5), "José Ramírez", "Tienda virtual", "Mi Pyme Store", "Tarjeta", 36_200, "Confirmada")
        ];

        Pedidos =
        [
            new(120, "P-000120", ahora.AddHours(-1), "Acuario El Arrecife S.A.", "Vendedor en ruta", "Domicilio", hoyD.AddDays(1), 96_220, "Preparación"),
            new(119, "P-000119", ahora.AddHours(-5), "Sofía Alvarado", "Mi Pyme Store", "Domicilio", hoyD, 22_800, "En ruta"),
            new(118, "P-000118", ahora.AddDays(-1), "José Ramírez", "Tienda física", "Retiro", hoyD, 8_500, "Listo para retiro"),
            new(117, "P-000117", ahora.AddDays(-1), "Pet Shop San Carlos", "Teléfono", "Domicilio", hoyD, 86_900, "Pendiente"),
            new(116, "P-000116", ahora.AddDays(-3), "Mascotas Felices Ltda.", "Odoo", "Domicilio", hoyD.AddDays(-2), 154_000, "Completado"),
            new(115, "P-000115", ahora.AddDays(-4), "María Fernández", "Teléfono", "Retiro", hoyD.AddDays(-3), 5_200, "Cancelado")
        ];

        Entregas =
        [
            new(51, "P-000119", "Sofía Alvarado", "Heredia, San Francisco, 200 m norte del parque", hoyD, "repartidor", "Diego Mora", "En ruta", null),
            new(52, "P-000117", "Pet Shop San Carlos", "Ciudad Quesada, frente a la catedral", hoyD, "repartidor", "Diego Mora", "Programada", null),
            new(53, "P-000120", "Acuario El Arrecife S.A.", "San José, Escazú, Plaza Comercial local 4", hoyD.AddDays(1), "repartidor", "Diego Mora", "Programada", null),
            new(50, "P-000116", "Mascotas Felices Ltda.", "Alajuela centro, 100 m sur del mercado", hoyD.AddDays(-2), "repartidor", "Diego Mora", "Entregada", "Recibió: encargado de bodega"),
            new(49, "P-000112", "Pet Shop San Carlos", "Ciudad Quesada, frente a la catedral", hoyD.AddDays(-4), "repartidor", "Diego Mora", "Reprogramada", "Local cerrado, se reprograma")
        ];

        Facturas =
        [
            new(1, "00100001010000000241", ahora.AddMinutes(-30), "María Fernández", "Contado", 14_350, 0, "Aceptada", null),
            new(2, "00100001010000000240", ahora.AddHours(-2), "José Ramírez", "Contado", 7_500, 0, "Aceptada", null),
            new(3, "00100001010000000239", ahora.AddHours(-3), "Acuario El Arrecife S.A.", "Crédito", 96_220, 96_220, "Procesando", hoyD.AddDays(30)),
            new(4, "00100001010000000236", ahora.AddDays(-1), "Pet Shop San Carlos", "Crédito", 86_900, 86_900, "Aceptada", hoyD.AddDays(29)),
            new(5, "00100001010000000234", ahora.AddDays(-3), "Mascotas Felices Ltda.", "Contado", 154_000, 0, "Aceptada", null),
            new(6, "00100001010000000221", ahora.AddDays(-35), "Acuario El Arrecife S.A.", "Crédito", 58_400, 29_180, "Aceptada", hoyD.AddDays(-5)),
            new(7, "00100001010000000219", ahora.AddDays(-36), "Cliente de contado", "Contado", 12_000, 12_000, "Rechazada", null)
        ];

        Comisiones =
        [
            new("Valeria Solís", "Noviembre 2026", 412_600, 3, "Por liquidar"),
            new("Mario Brenes", "Noviembre 2026", 638_200, 4, "Por liquidar"),
            new("Valeria Solís", "Octubre 2026", 385_900, 3, "Liquidada"),
            new("Mario Brenes", "Octubre 2026", 702_450, 4, "Liquidada")
        ];

        Sincronizaciones =
        [
            new(301, "Mi Pyme Store", ahora.AddMinutes(-15), "Automática", "Ventas", 4, 0, "Exitosa"),
            new(300, "Odoo", ahora.AddMinutes(-20), "Automática", "Clientes mayoristas", 12, 1, "Con advertencias"),
            new(299, "Mi Pyme Store", ahora.AddMinutes(-75), "Automática", "Existencias", 38, 0, "Exitosa"),
            new(298, "Odoo", ahora.AddHours(-2), "Manual", "Pedidos", 3, 0, "Exitosa"),
            new(297, "Odoo", ahora.AddHours(-6), "Automática", "Existencias", 0, 1, "Fallida")
        ];

        ErroresSincronizacion =
        [
            new(41, "Odoo", ahora.AddMinutes(-20), "Cliente", "res.partner/882", "La cédula jurídica ya existe en el BackOffice con otro nombre", "Sin resolver"),
            new(40, "Odoo", ahora.AddHours(-6), "Existencias", "-", "Tiempo de espera agotado al conectar con el servicio externo", "Sin resolver"),
            new(39, "Mi Pyme Store", ahora.AddDays(-2), "Producto", "SKU PLA-099", "Producto sin equivalente en el catálogo del BackOffice", "Resuelto")
        ];
    }

    private void GenerarLecturas(DateTime ahora)
    {
        var aleatorio = new Random(42);
        var baseHora = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, ahora.Minute >= 30 ? 30 : 0, 0);
        foreach (var acuario in Acuarios)
        {
            for (var i = 47; i >= 0; i--)
            {
                // El sensor del acuario 4 dejó de reportar hace 3 horas.
                if (acuario.Id == 4 && i < 6) continue;

                var fecha = baseHora.AddMinutes(-30 * i);
                var ciclo = Math.Sin((fecha.Hour - 9) / 24.0 * 2 * Math.PI);
                var temperatura = 25 + 1.6 * ciclo + aleatorio.NextDouble() * 0.6 - 0.3;
                var humedad = 68 - 6 * ciclo + aleatorio.NextDouble() * 2 - 1;

                // La cuarentena se está calentando en las últimas lecturas.
                if (acuario.Id == 2 && i < 6) temperatura += 3.5 + (6 - i) * 0.4;

                Lecturas.Add(new(acuario.Id, fecha, Math.Round((decimal)temperatura, 1), Math.Round((decimal)humedad, 1)));
            }
        }
    }

    // ---------- Consultas que usan los controladores ----------

    public Usuario? Autenticar(string nombreUsuario, string clave)
    {
        // Prototipo: en el sistema real la contraseña se guarda con hash y se registran los intentos fallidos.
        var usuario = Usuarios.FirstOrDefault(u =>
            string.Equals(u.NombreUsuario, nombreUsuario.Trim(), StringComparison.OrdinalIgnoreCase));
        return usuario is { Activo: true } && clave == ClaveDemo ? usuario : null;
    }

    public IReadOnlyList<ExistenciaVM> ConsultarExistencias() =>
        Existencias
            .Join(Productos.Where(p => p.Activo), e => e.ProductoId, p => p.Id, (e, p) => new ExistenciaVM(p, e))
            .OrderBy(x => x.Producto.Categoria).ThenBy(x => x.Producto.Nombre)
            .ToList();

    public AcuarioResumenVM ResumenAcuario(Acuario acuario)
    {
        var ultima = Lecturas.Where(l => l.AcuarioId == acuario.Id).MaxBy(l => l.Fecha);
        var dispositivos = Dispositivos.Where(d => d.AcuarioId == acuario.Id).ToList();
        return new AcuarioResumenVM(acuario, ultima, dispositivos, FueraDeRango(acuario, ultima));
    }

    public static bool FueraDeRango(Acuario a, LecturaAmbiental? l) =>
        l is not null && (l.Temperatura < a.TempMin || l.Temperatura > a.TempMax || l.Humedad < a.HumMin || l.Humedad > a.HumMax);

    public bool ExisteCodigoProducto(string codigo)
    {
        // DN01: comparación sin distinguir mayúsculas ni espacios al inicio o al final.
        var normalizado = codigo.Trim();
        return Productos.Any(p => string.Equals(p.Codigo.Trim(), normalizado, StringComparison.OrdinalIgnoreCase));
    }

    public Producto AgregarProducto(ProductoForm form)
    {
        lock (_bloqueo)
        {
            var producto = new Producto(Productos.Max(p => p.Id) + 1, form.Codigo.Trim().ToUpperInvariant(), form.Nombre.Trim(),
                form.Categoria, form.PrecioDetalle!.Value, form.CostoUnitario!.Value, true);
            Productos.Add(producto);
            return producto;
        }
    }

    public Cultivo AgregarCultivo(CultivoForm form)
    {
        lock (_bloqueo)
        {
            var especie = Especies.First(e => e.Id == form.EspecieId);
            var espacio = Espacios.First(e => e.Id == form.EspacioId);
            var id = Cultivos.Max(c => c.Id) + 1;
            var cultivo = new Cultivo(id, $"CUL-{DateTime.Today.Year}-{39 + id:000}", especie.NombreComun, espacio.Nombre,
                form.TipoProduccion, form.CantidadPlantada!.Value, 0, 0, 0, "Plantado",
                DateOnly.FromDateTime(form.FechaInicio!.Value), "En proceso");
            Cultivos.Add(cultivo);
            return cultivo;
        }
    }
}
