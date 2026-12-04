using Cfarm.Data.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Cfarm.Data;

/// <summary>
/// Datos iniciales que se cargan con la migración. Los productos, categorías y precios de venta
/// se tomaron del catálogo de cfarmcr.com; clientes, ventas y usuarios son de prueba.
/// Las fechas son fijas para que la migración no cambie cada vez que se compila.
/// </summary>
internal static class DatosIniciales
{
    /// <summary>Contraseña de prueba de todos los usuarios iniciales: Cfarm2026!</summary>
    private const string ClavePrueba = "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=";

    private static readonly DateTime Base = new(2026, 12, 1, 12, 0, 0);
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(Base);
    private const decimal TasaIva = 0.13m;

    // Ids de referencia
    private const int Admin = 1, Colaborador = 2, Vendedora = 3, Repartidor = 4, Vendedor2 = 8;
    private const int EstanqueA1 = 1, EstanqueA2 = 2, EstanqueB1 = 3, EstanqueB2 = 4, AreaVenta = 5, Bodega = 6;

    public static void Cargar(ModelBuilder b)
    {
        CargarSeguridad(b);
        var productos = CargarInventario(b);
        CargarProduccion(b);
        CargarComercial(b, productos);
        CargarMonitoreo(b);
    }

    private static void CargarSeguridad(ModelBuilder b)
    {
        b.Entity<Rol>().HasData(
            new Rol { Id = 1, Nombre = "Administrador", Descripcion = "Gestiona catálogos, usuarios, roles y permisos, el agente de IA, las integraciones y los reportes." },
            new Rol { Id = 2, Nombre = "Colaborador", Descripcion = "Registra producción, inventario, ventas, pedidos y clientes, y consulta entregas." },
            new Rol { Id = 3, Nombre = "Vendedor", Descripcion = "Registra ventas, pedidos y reservas, atiende clientes y consulta existencias." },
            new Rol { Id = 4, Nombre = "Repartidor", Descripcion = "Consulta las entregas asignadas y actualiza su estado." },
            new Rol { Id = 5, Nombre = "Encargado de inventario", Descripcion = "Consulta los movimientos de un producto." },
            new Rol { Id = 6, Nombre = "Usuario de facturación", Descripcion = "Genera y consulta facturas electrónicas y registra pagos." },
            new Rol { Id = 7, Nombre = "Usuario financiero", Descripcion = "Consulta cuentas por cobrar y liquida comisiones." });

        Usuario U(int id, string usuario, string nombre, int rol, bool activo, int horasDesdeAcceso) => new()
        {
            Id = id, NombreUsuario = usuario, NombreCompleto = nombre, Correo = $"{usuario}@cfarm.demo",
            ClaveHash = ClavePrueba, RolId = rol, Activo = activo,
            UltimoAcceso = Base.AddHours(-horasDesdeAcceso), FechaCreacion = new DateTime(2026, 9, 23)
        };

        b.Entity<Usuario>().HasData(
            U(1, "admin", "Ana Rodríguez", 1, true, 1),
            U(2, "colaborador", "Carlos Jiménez", 2, true, 3),
            U(3, "vendedor", "Valeria Solís", 3, true, 1),
            U(4, "repartidor", "Diego Mora", 4, true, 24),
            U(5, "inventario", "Irene Castro", 5, true, 48),
            U(6, "facturacion", "Fernando Vargas", 6, true, 5),
            U(7, "financiero", "Laura Quesada", 7, true, 72),
            U(8, "vendedor2", "Mario Brenes", 3, false, 960));
    }

    private static Dictionary<int, decimal> CargarInventario(ModelBuilder b)
    {
        string[] categorias = ["Plantas", "Peces", "Invertebrados", "Alimentos", "Aditivos", "Filtración", "Iluminación", "Hardscape", "Smart", "Otros"];
        b.Entity<Categoria>().HasData(categorias.Select((n, i) => new Categoria { Id = i + 1, Nombre = n }));

        Producto P(int id, string codigo, string nombre, int categoria, decimal precio, decimal costo, int minima, bool activo = true) => new()
        {
            Id = id, Codigo = codigo, Nombre = nombre, CategoriaId = categoria,
            PrecioDetalle = precio, CostoUnitario = costo, ExistenciaMinima = minima, Activo = activo
        };

        Producto[] productos =
        [
            P(1, "PEZ-001", "Pez Ancistrus", 2, 2000, 950, 20),
            P(2, "PEZ-002", "Pez Ángel Glow M", 2, 5000, 2300, 10),
            P(3, "PEZ-003", "Locha cara de caballo", 2, 3500, 1600, 5),
            P(4, "CAM-001", "Neocaridina azul", 3, 2500, 1100, 10),
            P(5, "PLA-001", "Anubias barteri", 1, 5000, 1300, 10),
            P(6, "PLA-002", "Bacopa caroliniana", 1, 1250, 300, 10),
            P(7, "PLA-003", "Hydrocotyle tripartita", 1, 3000, 800, 10),
            P(8, "PLA-004", "Alternanthera reineckii", 1, 1250, 320, 10),
            P(9, "ALI-001", "Sera Vipachips wafers 100 ml (37 g)", 4, 6250, 3900, 12),
            P(10, "FIL-001", "Filtro externo canister en acero 304, 24 L", 6, 474_100, 310_000, 2),
            P(11, "ILU-001", "Week Aqua M300PRO-K lámpara LED RGB+UV 1500 lm", 7, 75_300, 47_000, 2),
            P(12, "ADI-001", "Aquas acondicionador de agua 100 ml", 5, 4000, 2200, 10),
            P(13, "HAR-001", "Sustrato orgánico Aqua Soil 1-4 mm, 3 L", 8, 12_700, 7600, 5, activo: false)
        ];
        b.Entity<Producto>().HasData(productos);

        b.Entity<Ubicacion>().HasData(
            new Ubicacion { Id = EstanqueA1, Nombre = "Estanque A1", Tipo = "Estanque" },
            new Ubicacion { Id = EstanqueA2, Nombre = "Estanque A2", Tipo = "Estanque" },
            new Ubicacion { Id = EstanqueB1, Nombre = "Estanque B1", Tipo = "Estanque" },
            new Ubicacion { Id = EstanqueB2, Nombre = "Estanque B2", Tipo = "Estanque" },
            new Ubicacion { Id = AreaVenta, Nombre = "Área de venta", Tipo = "Tienda" },
            new Ubicacion { Id = Bodega, Nombre = "Bodega", Tipo = "Bodega" });

        Existencia E(int producto, int ubicacion, int fisica, int reservada) =>
            new() { ProductoId = producto, UbicacionId = ubicacion, CantidadFisica = fisica, CantidadReservada = reservada };

        b.Entity<Existencia>().HasData(
            E(1, EstanqueA1, 120, 20), E(2, EstanqueA2, 60, 10), E(3, EstanqueB1, 15, 3), E(4, EstanqueB2, 8, 8),
            E(5, AreaVenta, 40, 5), E(6, AreaVenta, 25, 0), E(7, AreaVenta, 12, 4), E(8, AreaVenta, 4, 6),
            E(9, Bodega, 36, 0), E(10, Bodega, 7, 1), E(11, Bodega, 3, 0), E(12, Bodega, 22, 2));

        var m = 0L;
        MovimientoInventario M(int dias, int producto, int ubicacion, string tipo, int cantidad, string referencia, int usuario) => new()
        {
            Id = ++m, Fecha = Base.AddDays(-dias), ProductoId = producto, UbicacionId = ubicacion,
            Tipo = tipo, Cantidad = cantidad, Referencia = referencia, UsuarioId = usuario
        };

        b.Entity<MovimientoInventario>().HasData(
            M(20, 9, Bodega, "Entrada por recepción", 48, "REC-0039", Admin),
            M(15, 5, AreaVenta, "Ingreso de cosecha", 30, "COS-0021", Colaborador),
            M(12, 1, EstanqueA1, "Entrada por recepción", 150, "REC-0041", Admin),
            M(10, 8, AreaVenta, "Ingreso de cosecha", 15, "COS-0022", Colaborador),
            M(9, 1, EstanqueA1, "Traslado (salida)", -10, "TRA-0017", Colaborador),
            M(9, 1, EstanqueA1, "Traslado (entrada)", 10, "TRA-0017", Colaborador),
            M(8, 9, Bodega, "Salida por venta", -12, "V-000228", Vendedora),
            M(7, 5, AreaVenta, "Ingreso de cosecha", 20, "COS-0024", Colaborador),
            M(6, 1, EstanqueA1, "Pérdida", -5, "PER-0102", Colaborador),
            M(5, 8, AreaVenta, "Pérdida", -6, "PER-0104", Colaborador),
            M(4, 1, EstanqueA1, "Salida por venta", -12, "V-000231", Vendedora),
            M(3, 5, AreaVenta, "Salida por venta", -10, "V-000236", Vendedora),
            M(2, 1, EstanqueA1, "Ajuste por conteo", -3, "AJU-0008", Admin),
            M(2, 8, AreaVenta, "Salida por venta", -5, "V-000240", Vendedora),
            M(1, 1, EstanqueA1, "Salida por retiro de pedido", -10, "P-000118", Vendedora));

        b.Entity<Proveedor>().HasData(
            new Proveedor { Id = 1, Identificacion = "3-101-200300", Nombre = "Acuarios del Pacífico S.A.", Telefono = "2222-1010", Correo = "ventas@pacifico.demo" },
            new Proveedor { Id = 2, Identificacion = "3-101-400500", Nombre = "Importadora AquaTrop", Telefono = "2290-2020", Correo = "pedidos@aquatrop.demo" },
            new Proveedor { Id = 3, Identificacion = "3-101-600700", Nombre = "Distribuidora Peces CR", Telefono = "2440-3030", Correo = "info@pecescr.demo" });

        // Órdenes de compra: el subtotal sale de las líneas; impuestos y transporte van como cargos separados.
        var costo = productos.ToDictionary(p => p.Id, p => p.CostoUnitario);
        var ordenes = new List<OrdenCompra>();
        var lineasOrden = new List<OrdenCompraDetalle>();
        var d = 0;
        void Orden(int id, int dias, int proveedor, string estado, decimal transporte, params (int Producto, int Cantidad, int Recibida)[] lineas)
        {
            var subtotal = lineas.Sum(l => l.Cantidad * costo[l.Producto]);
            ordenes.Add(new OrdenCompra
            {
                Id = id, Numero = $"OC-{44 + id:0000}", Fecha = Hoy.AddDays(-dias), ProveedorId = proveedor, Estado = estado,
                Subtotal = subtotal, Impuestos = Math.Round(subtotal * TasaIva, 2), Transporte = transporte,
                Total = subtotal + Math.Round(subtotal * TasaIva, 2) + transporte
            });
            lineasOrden.AddRange(lineas.Select(l => new OrdenCompraDetalle
            {
                Id = ++d, OrdenCompraId = id, ProductoId = l.Producto, Cantidad = l.Cantidad,
                CantidadRecibida = l.Recibida, CostoUnitario = costo[l.Producto]
            }));
        }

        Orden(1, 14, 1, "Recibida", 4600, (1, 60, 60), (9, 10, 10), (12, 20, 20), (7, 25, 25));
        Orden(2, 6, 2, "Parcial", 5950, (11, 4, 4), (2, 40, 40), (4, 40, 20), (7, 45, 0));
        Orden(3, 2, 3, "Enviada", 1380, (3, 30, 0), (7, 45, 0));
        Orden(4, 1, 2, "Cancelada", 1500, (12, 10, 0), (7, 35, 0));
        b.Entity<OrdenCompra>().HasData(ordenes);
        b.Entity<OrdenCompraDetalle>().HasData(lineasOrden);

        return productos.ToDictionary(p => p.Id, p => p.PrecioDetalle);
    }

    private static void CargarProduccion(ModelBuilder b)
    {
        b.Entity<Especie>().HasData(
            new Especie { Id = 1, NombreCientifico = "Anubias barteri", NombreComun = "Anubias", DiasEstimados = 120 },
            new Especie { Id = 2, NombreCientifico = "Bacopa caroliniana", NombreComun = "Bacopa", DiasEstimados = 45 },
            new Especie { Id = 3, NombreCientifico = "Hydrocotyle tripartita", NombreComun = "Hydrocotyle", DiasEstimados = 60 },
            new Especie { Id = 4, NombreCientifico = "Alternanthera reineckii", NombreComun = "Alternanthera", DiasEstimados = 50 },
            new Especie { Id = 5, NombreCientifico = "Hottonia palustris", NombreComun = "Hottonia", DiasEstimados = 40, Activa = false });

        b.Entity<EspacioProduccion>().HasData(
            new EspacioProduccion { Id = 1, Nombre = "Invernadero 1 · Mesa 1", Tipo = "Mesa de cultivo" },
            new EspacioProduccion { Id = 2, Nombre = "Invernadero 1 · Mesa 2", Tipo = "Mesa de cultivo" },
            new EspacioProduccion { Id = 3, Nombre = "Sala de propagación", Tipo = "Propagación" },
            new EspacioProduccion { Id = 4, Nombre = "Pecera de cultivo emergido", Tipo = "Pecera" },
            new EspacioProduccion { Id = 5, Nombre = "Invernadero 2 · Mesa 1", Tipo = "Mesa de cultivo", Activo = false });

        Cultivo C(int id, string codigo, int especie, int espacio, string tipo, int plantada, int perdidas, int cosechadas,
            int ingresadas, string etapa, int dias, string estado) => new()
        {
            Id = id, Codigo = codigo, EspecieId = especie, EspacioId = espacio, TipoProduccion = tipo,
            CantidadPlantada = plantada, Perdidas = perdidas, Cosechadas = cosechadas, Ingresadas = ingresadas,
            Etapa = etapa, FechaInicio = Hoy.AddDays(-dias), Estado = estado
        };

        b.Entity<Cultivo>().HasData(
            C(1, "CUL-2026-031", 1, 1, "Continua", 80, 6, 50, 50, "Listo para venta", 150, "En proceso"),
            C(2, "CUL-2026-034", 2, 2, "Única", 60, 4, 0, 0, "Crecimiento", 55, "En proceso"),
            C(3, "CUL-2026-036", 4, 4, "Continua", 40, 7, 15, 15, "Listo para venta", 60, "En proceso"),
            C(4, "CUL-2026-038", 3, 3, "Única", 50, 2, 0, 0, "Enraizamiento", 20, "En proceso"),
            C(5, "CUL-2026-039", 4, 2, "Única", 30, 0, 0, 0, "Plantado", 4, "En proceso"),
            C(6, "CUL-2026-025", 2, 1, "Única", 45, 5, 40, 32, "Listo para venta", 120, "Finalizado"),
            C(7, "CUL-2026-028", 5, 3, "Única", 25, 25, 0, 0, "Enraizamiento", 90, "Cancelado"));
    }

    private static void CargarComercial(ModelBuilder b, Dictionary<int, decimal> precio)
    {
        b.Entity<ListaPrecios>().HasData(
            new ListaPrecios { Id = 1, Nombre = "Mayorista A", Descuento = 15 },
            new ListaPrecios { Id = 2, Nombre = "Mayorista B", Descuento = 10 });
        var descuentoLista = new Dictionary<int, decimal> { [1] = 15, [2] = 10 };

        Cliente Cl(int id, string identificacion, string nombre, string telefono, string correo, int? lista = null,
            decimal credito = 0, bool activo = true) => new()
        {
            Id = id, Identificacion = identificacion, Nombre = nombre, Telefono = telefono, Correo = correo,
            Tipo = lista is null ? "Detalle" : "Mayorista", ListaPreciosId = lista, LimiteCredito = credito, Activo = activo
        };

        Cliente[] clientes =
        [
            Cl(1, "1-1234-0567", "María Fernández", "8812-3344", "maria.f@correo.demo"),
            Cl(2, "3-101-456789", "Acuario El Arrecife S.A.", "2255-6677", "compras@arrecife.demo", 1, 500_000),
            Cl(3, "3-101-998877", "Mascotas Felices Ltda.", "2440-1122", "pedidos@mascotas.demo", 2, 300_000),
            Cl(4, "2-0456-0789", "José Ramírez", "8701-5566", "jose.r@correo.demo"),
            Cl(5, "1-0987-0654", "Sofía Alvarado", "8899-0011", "sofia.a@correo.demo"),
            Cl(6, "3-101-112233", "Pet Shop San Carlos", "2460-3344", "info@petsc.demo", 2, 250_000),
            Cl(7, "1-1111-2222", "Ricardo Ugalde", "8600-7788", "r.ugalde@correo.demo", activo: false)
        ];
        b.Entity<Cliente>().HasData(clientes);
        var listaDe = clientes.ToDictionary(c => c.Id, c => c.ListaPreciosId);

        // Precio de línea con el descuento de la lista del cliente. Los precios incluyen IVA.
        (decimal Bruto, decimal Descuento) Linea(int? cliente, int producto, int cantidad)
        {
            var bruto = precio[producto] * cantidad;
            var lista = cliente is int c ? listaDe[c] : null;
            var descuento = lista is int l ? Math.Round(bruto * descuentoLista[l] / 100m, 2) : 0;
            return (bruto, descuento);
        }

        // ---------- Ventas ----------
        var ventas = new List<Venta>();
        var lineasVenta = new List<VentaDetalle>();
        var dv = 0;
        void V(int id, double horas, int? cliente, int? vendedor, string canal, string metodo, string estado, params (int Producto, int Cantidad)[] lineas)
        {
            decimal bruto = 0, descuento = 0;
            foreach (var l in lineas)
            {
                var (lb, ld) = Linea(cliente, l.Producto, l.Cantidad);
                bruto += lb; descuento += ld;
                lineasVenta.Add(new VentaDetalle
                {
                    Id = ++dv, VentaId = id, ProductoId = l.Producto, Cantidad = l.Cantidad,
                    PrecioUnitario = precio[l.Producto], Descuento = ld, Total = lb - ld
                });
            }
            var total = bruto - descuento;
            var impuesto = Math.Round(total - total / (1 + TasaIva), 2);
            ventas.Add(new Venta
            {
                Id = id, Numero = $"V-{id:000000}", Fecha = Base.AddHours(-horas), ClienteId = cliente, VendedorId = vendedor,
                Canal = canal, MetodoPago = metodo, Subtotal = bruto - impuesto, Descuento = descuento,
                Impuesto = impuesto, Total = total, Estado = estado
            });
        }

        V(233, 120, 4, null, "Mi Pyme Store", "Tarjeta", "Confirmada", (11, 1), (12, 2));
        V(234, 72, 3, Vendedor2, "Odoo", "Transferencia", "Confirmada", (2, 20), (4, 15), (9, 4));
        V(235, 48, 1, Vendedora, "Tienda física", "Efectivo", "Anulada", (12, 1));
        V(236, 27, 6, Vendedora, "Teléfono", "Crédito", "Confirmada", (5, 10), (1, 12), (6, 8));
        V(237, 25, 5, null, "Mi Pyme Store", "Tarjeta", "Confirmada", (9, 2), (7, 3), (12, 1));
        V(238, 4, null, Colaborador, "Tienda física", "SINPE Móvil", "Abierta", (3, 1));
        V(239, 3, 2, Vendedor2, "Odoo", "Crédito", "Confirmada", (1, 20), (5, 6), (11, 1));
        V(240, 2, 4, Vendedora, "Tienda física", "Efectivo", "Confirmada", (8, 5), (6, 1));
        V(241, 0.5, 1, Vendedora, "Tienda física", "Tarjeta", "Confirmada", (5, 2), (12, 1));
        b.Entity<Venta>().HasData(ventas);
        b.Entity<VentaDetalle>().HasData(lineasVenta);

        // ---------- Facturas y pagos (solo ventas confirmadas) ----------
        var facturas = new List<Factura>();
        var pagos = new List<Pago>();
        var f = 0;
        foreach (var v in ventas.Where(v => v.Estado == "Confirmada"))
        {
            var credito = v.MetodoPago == "Crédito";
            var factura = new Factura
            {
                Id = ++f, Consecutivo = $"00100001010000000{v.Id:000}", Fecha = v.Fecha.AddMinutes(5),
                VentaId = v.Id, ClienteId = v.ClienteId, Condicion = credito ? "Crédito" : "Contado",
                Total = v.Total, Saldo = credito ? v.Total : 0,
                EstadoHacienda = v.Id == 239 ? "Procesando" : "Aceptada",
                Vencimiento = credito ? DateOnly.FromDateTime(v.Fecha).AddDays(30) : null
            };
            facturas.Add(factura);
            if (!credito)
            {
                pagos.Add(new Pago { Id = pagos.Count + 1, FacturaId = factura.Id, Fecha = factura.Fecha, Monto = v.Total, Metodo = v.MetodoPago });
            }
        }

        // Una factura de crédito anterior con un abono, y una rechazada por Hacienda.
        facturas.Add(new Factura
        {
            Id = ++f, Consecutivo = "00100001010000000221", Fecha = Base.AddDays(-35), ClienteId = 2, Condicion = "Crédito",
            Total = 58_400, Saldo = 29_180, EstadoHacienda = "Aceptada", Vencimiento = Hoy.AddDays(-5)
        });
        pagos.Add(new Pago { Id = pagos.Count + 1, FacturaId = f, Fecha = Base.AddDays(-20), Monto = 29_220, Metodo = "Transferencia", Referencia = "TRF-88213" });
        facturas.Add(new Factura
        {
            Id = ++f, Consecutivo = "00100001010000000219", Fecha = Base.AddDays(-36), Condicion = "Contado",
            Total = 12_000, Saldo = 12_000, EstadoHacienda = "Rechazada"
        });
        b.Entity<Factura>().HasData(facturas);
        b.Entity<Pago>().HasData(pagos);

        b.Entity<Comision>().HasData(
            new Comision { Id = 1, VendedorId = Vendedora, Periodo = new DateOnly(2026, 10, 1), VentasPagadas = 385_900, Porcentaje = 3, Estado = "Liquidada" },
            new Comision { Id = 2, VendedorId = Vendedor2, Periodo = new DateOnly(2026, 10, 1), VentasPagadas = 702_450, Porcentaje = 4, Estado = "Liquidada" },
            new Comision { Id = 3, VendedorId = Vendedora, Periodo = new DateOnly(2026, 11, 1), VentasPagadas = 412_600, Porcentaje = 3, Estado = "Por liquidar" },
            new Comision { Id = 4, VendedorId = Vendedor2, Periodo = new DateOnly(2026, 11, 1), VentasPagadas = 638_200, Porcentaje = 4, Estado = "Por liquidar" });

        // ---------- Pedidos y entregas ----------
        var pedidos = new List<Pedido>();
        var lineasPedido = new List<PedidoDetalle>();
        var dp = 0;
        void Pe(int id, int horas, int cliente, string origen, string tipoEntrega, int diasAcordados, string estado, params (int Producto, int Cantidad)[] lineas)
        {
            decimal total = 0;
            foreach (var l in lineas)
            {
                var (lb, ld) = Linea(cliente, l.Producto, l.Cantidad);
                total += lb - ld;
                lineasPedido.Add(new PedidoDetalle
                {
                    Id = ++dp, PedidoId = id, ProductoId = l.Producto, Cantidad = l.Cantidad,
                    PrecioUnitario = precio[l.Producto], Total = lb - ld
                });
            }
            pedidos.Add(new Pedido
            {
                Id = id, Numero = $"P-{id:000000}", Fecha = Base.AddHours(-horas), ClienteId = cliente, Origen = origen,
                TipoEntrega = tipoEntrega, FechaAcordada = Hoy.AddDays(diasAcordados), Total = total, Estado = estado
            });
        }

        Pe(115, 96, 1, "Teléfono", "Retiro", -3, "Cancelado", (12, 1));
        Pe(116, 72, 3, "Odoo", "Domicilio", -2, "Completado", (2, 10), (4, 10));
        Pe(117, 24, 6, "Teléfono", "Domicilio", 0, "Pendiente", (5, 6), (6, 10));
        Pe(118, 24, 4, "Tienda física", "Retiro", 0, "Listo para retiro", (1, 4));
        Pe(119, 5, 5, "Mi Pyme Store", "Domicilio", 0, "En ruta", (9, 2), (12, 2));
        Pe(120, 1, 2, "Vendedor en ruta", "Domicilio", 1, "Preparación", (1, 20), (7, 10));
        b.Entity<Pedido>().HasData(pedidos);
        b.Entity<PedidoDetalle>().HasData(lineasPedido);

        b.Entity<Entrega>().HasData(
            new Entrega { Id = 49, PedidoId = 117, Direccion = "Ciudad Quesada, frente a la catedral", Fecha = Hoy.AddDays(-1), RepartidorId = Repartidor, Estado = "Reprogramada", Observacion = "Local cerrado, se reprograma" },
            new Entrega { Id = 50, PedidoId = 116, Direccion = "Alajuela centro, 100 m sur del mercado", Fecha = Hoy.AddDays(-2), RepartidorId = Repartidor, Estado = "Entregada", Observacion = "Recibió: encargado de bodega" },
            new Entrega { Id = 51, PedidoId = 119, Direccion = "Heredia, San Francisco, 200 m norte del parque", Fecha = Hoy, RepartidorId = Repartidor, Estado = "En ruta" },
            new Entrega { Id = 52, PedidoId = 117, Direccion = "Ciudad Quesada, frente a la catedral", Fecha = Hoy, RepartidorId = Repartidor, Estado = "Programada" },
            new Entrega { Id = 53, PedidoId = 120, Direccion = "San José, Escazú, Plaza Comercial local 4", Fecha = Hoy.AddDays(1), RepartidorId = Repartidor, Estado = "Programada" });
    }

    private static void CargarMonitoreo(ModelBuilder b)
    {
        b.Entity<Acuario>().HasData(
            new Acuario { Id = 1, Nombre = "Exhibición principal", Ubicacion = "Tienda", TemperaturaMin = 22, TemperaturaMax = 29, HumedadMin = 55, HumedadMax = 80 },
            new Acuario { Id = 2, Nombre = "Cuarentena", Ubicacion = "Bodega", TemperaturaMin = 22, TemperaturaMax = 29, HumedadMin = 55, HumedadMax = 80 },
            new Acuario { Id = 3, Nombre = "Plantado 120 L", Ubicacion = "Tienda", TemperaturaMin = 22, TemperaturaMax = 29, HumedadMin = 55, HumedadMax = 80 },
            new Acuario { Id = 4, Nombre = "Cría de camarones", Ubicacion = "Invernadero 1", TemperaturaMin = 22, TemperaturaMax = 29, HumedadMin = 55, HumedadMax = 80 });

        b.Entity<Dispositivo>().HasData(
            new Dispositivo { Id = 1, AcuarioId = 1, Nombre = "Sensor MOES T-01", Tipo = "Sensor MOES", Conectado = true, UltimoReporte = Base.AddMinutes(-4) },
            new Dispositivo { Id = 2, AcuarioId = 1, Nombre = "Luminaria LED principal", Tipo = "Luminaria", Conectado = true, UltimoReporte = Base.AddMinutes(-4), EstadoLuz = "Encendida" },
            new Dispositivo { Id = 3, AcuarioId = 2, Nombre = "Sensor MOES T-02", Tipo = "Sensor MOES", Conectado = true, UltimoReporte = Base.AddMinutes(-6) },
            new Dispositivo { Id = 4, AcuarioId = 2, Nombre = "Luminaria cuarentena", Tipo = "Luminaria", Conectado = true, UltimoReporte = Base.AddMinutes(-6), EstadoLuz = "Apagada" },
            new Dispositivo { Id = 5, AcuarioId = 3, Nombre = "Sensor MOES T-03", Tipo = "Sensor MOES", Conectado = true, UltimoReporte = Base.AddMinutes(-3) },
            new Dispositivo { Id = 6, AcuarioId = 3, Nombre = "Luminaria plantado", Tipo = "Luminaria", Conectado = true, UltimoReporte = Base.AddMinutes(-3), EstadoLuz = "Encendida" },
            new Dispositivo { Id = 7, AcuarioId = 4, Nombre = "Sensor MOES T-04", Tipo = "Sensor MOES", Conectado = false, UltimoReporte = Base.AddHours(-3), Error = "Sin respuesta de la aplicación del dispositivo" },
            new Dispositivo { Id = 8, AcuarioId = 4, Nombre = "Luminaria cría", Tipo = "Luminaria", Conectado = true, UltimoReporte = Base.AddMinutes(-8), EstadoLuz = "Encendida" });

        // Lecturas de las últimas 24 horas cada 30 minutos (semilla fija para que siempre sean iguales).
        var aleatorio = new Random(42);
        var lecturas = new List<LecturaAmbiental>();
        for (var acuario = 1; acuario <= 4; acuario++)
        {
            for (var i = 47; i >= 0; i--)
            {
                if (acuario == 4 && i < 6) continue; // el sensor T-04 dejó de reportar hace 3 horas

                var fecha = Base.AddMinutes(-30 * i);
                var ciclo = Math.Sin((fecha.Hour - 9) / 24.0 * 2 * Math.PI);
                var temperatura = 25 + 1.6 * ciclo + aleatorio.NextDouble() * 0.6 - 0.3;
                var humedad = 68 - 6 * ciclo + aleatorio.NextDouble() * 2 - 1;
                if (acuario == 2 && i < 6) temperatura += 3.5 + (6 - i) * 0.4; // la cuarentena se está calentando

                lecturas.Add(new LecturaAmbiental
                {
                    Id = lecturas.Count + 1, AcuarioId = acuario, Fecha = fecha,
                    Temperatura = Math.Round((decimal)temperatura, 1), Humedad = Math.Round((decimal)humedad, 1)
                });
            }
        }
        b.Entity<LecturaAmbiental>().HasData(lecturas);

        b.Entity<FuncionAgente>().HasData(
            new FuncionAgente { Id = 1, Codigo = "LECTURAS", Nombre = "Centralizar lecturas de temperatura y humedad (MOES)", Version = 3, Estado = "Validada", IntervaloMinutos = 15, ProximaEjecucion = Base.AddMinutes(11), UltimoResultado = "Exitosa" },
            new FuncionAgente { Id = 2, Codigo = "DISPOSITIVOS", Nombre = "Revisar conexión y errores de dispositivos", Version = 2, Estado = "Validada", IntervaloMinutos = 30, ProximaEjecucion = Base.AddMinutes(24), UltimoResultado = "Con advertencias" },
            new FuncionAgente { Id = 3, Codigo = "CONSOLIDAR", Nombre = "Consolidar información por acuario", Version = 1, Estado = "Validada", IntervaloMinutos = 60, ProximaEjecucion = Base.AddMinutes(41), UltimoResultado = "Exitosa" },
            new FuncionAgente { Id = 4, Codigo = "TENDENCIAS", Nombre = "Identificar tendencias ambientales", Version = 1, Estado = "No validada", IntervaloMinutos = 360, UltimoResultado = "Pendiente" },
            new FuncionAgente { Id = 5, Codigo = "ILUMINACION", Nombre = "Centralizar estados de iluminación", Version = 2, Estado = "Validada", IntervaloMinutos = 15, ProximaEjecucion = Base.AddMinutes(9), UltimoResultado = "Exitosa" });

        b.Entity<Sincronizacion>().HasData(
            new Sincronizacion { Id = 297, Plataforma = "Odoo", Fecha = Base.AddHours(-6), Tipo = "Automática", Entidad = "Existencias", Procesados = 0, Errores = 1, Resultado = "Fallida" },
            new Sincronizacion { Id = 298, Plataforma = "Odoo", Fecha = Base.AddHours(-2), Tipo = "Manual", Entidad = "Pedidos", Procesados = 3, Errores = 0, Resultado = "Exitosa" },
            new Sincronizacion { Id = 299, Plataforma = "Mi Pyme Store", Fecha = Base.AddMinutes(-75), Tipo = "Automática", Entidad = "Existencias", Procesados = 38, Errores = 0, Resultado = "Exitosa" },
            new Sincronizacion { Id = 300, Plataforma = "Odoo", Fecha = Base.AddMinutes(-20), Tipo = "Automática", Entidad = "Clientes mayoristas", Procesados = 12, Errores = 1, Resultado = "Con advertencias" },
            new Sincronizacion { Id = 301, Plataforma = "Mi Pyme Store", Fecha = Base.AddMinutes(-15), Tipo = "Automática", Entidad = "Ventas", Procesados = 4, Errores = 0, Resultado = "Exitosa" });

        b.Entity<ErrorSincronizacion>().HasData(
            new ErrorSincronizacion { Id = 39, Plataforma = "Mi Pyme Store", Fecha = Base.AddDays(-2), Entidad = "Producto", IdOrigen = "SKU PLA-099", Mensaje = "Producto sin equivalente en el catálogo del BackOffice", Estado = "Resuelto" },
            new ErrorSincronizacion { Id = 40, SincronizacionId = 297, Plataforma = "Odoo", Fecha = Base.AddHours(-6), Entidad = "Existencias", IdOrigen = "-", Mensaje = "Tiempo de espera agotado al conectar con el servicio externo", Estado = "Sin resolver" },
            new ErrorSincronizacion { Id = 41, SincronizacionId = 300, Plataforma = "Odoo", Fecha = Base.AddMinutes(-20), Entidad = "Cliente", IdOrigen = "res.partner/882", Mensaje = "La cédula jurídica ya existe en el BackOffice con otro nombre", Estado = "Sin resolver" });
    }
}
