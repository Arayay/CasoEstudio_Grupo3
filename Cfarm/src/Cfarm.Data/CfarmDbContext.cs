using Cfarm.Data.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Cfarm.Data;

/// <summary>
/// Contexto de Entity Framework Core 10 para la base de datos CfarmDB (SQL Server).
/// Cada módulo del sistema usa su propio esquema para que las tablas queden ordenadas.
/// </summary>
public class CfarmDbContext(DbContextOptions<CfarmDbContext> options) : DbContext(options)
{
    // seg · Usuarios y roles
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // inv · Inventario y compras
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Ubicacion> Ubicaciones => Set<Ubicacion>();
    public DbSet<Existencia> Existencias => Set<Existencia>();
    public DbSet<MovimientoInventario> Movimientos => Set<MovimientoInventario>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<OrdenCompra> OrdenesCompra => Set<OrdenCompra>();
    public DbSet<OrdenCompraDetalle> OrdenesCompraDetalle => Set<OrdenCompraDetalle>();

    // pro · Producción
    public DbSet<Especie> Especies => Set<Especie>();
    public DbSet<EspacioProduccion> EspaciosProduccion => Set<EspacioProduccion>();
    public DbSet<Cultivo> Cultivos => Set<Cultivo>();

    // cli · Clientes
    public DbSet<ListaPrecios> ListasPrecios => Set<ListaPrecios>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    // ven · Ventas y pedidos
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<VentaDetalle> VentasDetalle => Set<VentaDetalle>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoDetalle> PedidosDetalle => Set<PedidoDetalle>();

    // log · Entregas
    public DbSet<Entrega> Entregas => Set<Entrega>();

    // fac · Facturación
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Comision> Comisiones => Set<Comision>();

    // ia · IA y acuarios
    public DbSet<Acuario> Acuarios => Set<Acuario>();
    public DbSet<Dispositivo> Dispositivos => Set<Dispositivo>();
    public DbSet<LecturaAmbiental> Lecturas => Set<LecturaAmbiental>();
    public DbSet<FuncionAgente> FuncionesAgente => Set<FuncionAgente>();

    // intg · Integraciones
    public DbSet<Sincronizacion> Sincronizaciones => Set<Sincronizacion>();
    public DbSet<ErrorSincronizacion> ErroresSincronizacion => Set<ErrorSincronizacion>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Montos en colones con dos decimales y textos de 100 caracteres salvo que se indique otra cosa.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<string>().HaveMaxLength(100);
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        ConfigurarSeguridad(b);
        ConfigurarInventario(b);
        ConfigurarProduccion(b);
        ConfigurarComercial(b);
        ConfigurarFacturacion(b);
        ConfigurarMonitoreo(b);

        // Ninguna eliminación se propaga a otras tablas, salvo el detalle de un documento:
        // así se conserva el historial (ventas, movimientos, entregas) aunque se desactive un registro.
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
        b.Entity<OrdenCompraDetalle>().HasOne(d => d.OrdenCompra).WithMany(o => o.Detalles).OnDelete(DeleteBehavior.Cascade);
        b.Entity<VentaDetalle>().HasOne(d => d.Venta).WithMany(v => v.Detalles).OnDelete(DeleteBehavior.Cascade);
        b.Entity<PedidoDetalle>().HasOne(d => d.Pedido).WithMany(p => p.Detalles).OnDelete(DeleteBehavior.Cascade);

        DatosIniciales.Cargar(b);
    }

    private static void ConfigurarSeguridad(ModelBuilder b)
    {
        b.Entity<Rol>(e =>
        {
            e.ToTable("Rol", "seg");
            e.Property(x => x.Nombre).HasMaxLength(50);
            e.Property(x => x.Descripcion).HasMaxLength(300);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        b.Entity<Usuario>(e =>
        {
            e.ToTable("Usuario", "seg", t => t.HasCheckConstraint("CK_Usuario_Intentos", "[IntentosFallidos] >= 0"));
            e.Property(x => x.NombreUsuario).HasMaxLength(50);
            e.Property(x => x.Correo).HasMaxLength(150);
            e.Property(x => x.ClaveHash).HasMaxLength(200);
            e.Property(x => x.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");
            e.HasIndex(x => x.NombreUsuario).IsUnique();
            e.HasIndex(x => x.Correo).IsUnique();
            e.HasOne(x => x.Rol).WithMany(r => r.Usuarios).HasForeignKey(x => x.RolId);
        });
    }

    private static void ConfigurarInventario(ModelBuilder b)
    {
        b.Entity<Categoria>(e =>
        {
            e.ToTable("Categoria", "inv");
            e.Property(x => x.Nombre).HasMaxLength(60);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        b.Entity<Producto>(e =>
        {
            e.ToTable("Producto", "inv", t =>
            {
                t.HasCheckConstraint("CK_Producto_Precio", "[PrecioDetalle] >= 0");
                t.HasCheckConstraint("CK_Producto_Costo", "[CostoUnitario] >= 0");
                t.HasCheckConstraint("CK_Producto_Minima", "[ExistenciaMinima] >= 0");
            });
            e.Property(x => x.Codigo).HasMaxLength(20);
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.HasOne(x => x.Categoria).WithMany(c => c.Productos).HasForeignKey(x => x.CategoriaId);
        });

        b.Entity<Ubicacion>(e =>
        {
            e.ToTable("Ubicacion", "inv");
            e.Property(x => x.Nombre).HasMaxLength(60);
            e.Property(x => x.Tipo).HasMaxLength(30);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        b.Entity<Existencia>(e =>
        {
            e.ToTable("Existencia", "inv", t =>
            {
                t.HasCheckConstraint("CK_Existencia_Fisica", "[CantidadFisica] >= 0");
                t.HasCheckConstraint("CK_Existencia_Reservada", "[CantidadReservada] >= 0");
            });
            e.HasKey(x => new { x.ProductoId, x.UbicacionId });
            e.Ignore(x => x.Disponible);
            e.HasOne(x => x.Producto).WithMany(p => p.Existencias).HasForeignKey(x => x.ProductoId);
            e.HasOne(x => x.Ubicacion).WithMany().HasForeignKey(x => x.UbicacionId);
        });

        b.Entity<MovimientoInventario>(e =>
        {
            e.ToTable("MovimientoInventario", "inv", t => t.HasCheckConstraint("CK_Movimiento_Cantidad", "[Cantidad] <> 0"));
            e.Property(x => x.Tipo).HasMaxLength(40);
            e.Property(x => x.Referencia).HasMaxLength(30);
            e.HasIndex(x => new { x.ProductoId, x.Fecha });
        });

        b.Entity<Proveedor>(e =>
        {
            e.ToTable("Proveedor", "inv");
            e.Property(x => x.Identificacion).HasMaxLength(20);
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.Correo).HasMaxLength(150);
            e.HasIndex(x => x.Identificacion).IsUnique();
        });

        b.Entity<OrdenCompra>(e =>
        {
            e.ToTable("OrdenCompra", "inv", t =>
                t.HasCheckConstraint("CK_OrdenCompra_Estado", "[Estado] IN ('Borrador','Enviada','Parcial','Recibida','Cancelada')"));
            e.Property(x => x.Numero).HasMaxLength(20);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasIndex(x => x.Numero).IsUnique();
        });

        b.Entity<OrdenCompraDetalle>(e =>
        {
            e.ToTable("OrdenCompraDetalle", "inv", t =>
            {
                t.HasCheckConstraint("CK_OrdenDetalle_Cantidad", "[Cantidad] > 0");
                t.HasCheckConstraint("CK_OrdenDetalle_Recibida", "[CantidadRecibida] BETWEEN 0 AND [Cantidad]");
            });
        });
    }

    private static void ConfigurarProduccion(ModelBuilder b)
    {
        b.Entity<Especie>(e =>
        {
            e.ToTable("Especie", "pro", t => t.HasCheckConstraint("CK_Especie_Dias", "[DiasEstimados] > 0"));
            e.Property(x => x.NombreCientifico).HasMaxLength(120);
            e.Property(x => x.NombreComun).HasMaxLength(80);
            e.HasIndex(x => x.NombreCientifico).IsUnique();
        });

        b.Entity<EspacioProduccion>(e =>
        {
            e.ToTable("EspacioProduccion", "pro");
            e.Property(x => x.Nombre).HasMaxLength(80);
            e.Property(x => x.Tipo).HasMaxLength(30);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        b.Entity<Cultivo>(e =>
        {
            e.ToTable("Cultivo", "pro", t =>
            {
                t.HasCheckConstraint("CK_Cultivo_Tipo", "[TipoProduccion] IN ('Única','Continua')");
                t.HasCheckConstraint("CK_Cultivo_Cantidades",
                    "[CantidadPlantada] > 0 AND [Perdidas] >= 0 AND [Cosechadas] >= 0 AND [Ingresadas] BETWEEN 0 AND [Cosechadas]");
                t.HasCheckConstraint("CK_Cultivo_Estado", "[Estado] IN ('En proceso','Finalizado','Cancelado')");
            });
            e.Property(x => x.Codigo).HasMaxLength(20);
            e.Property(x => x.TipoProduccion).HasMaxLength(10);
            e.Property(x => x.Etapa).HasMaxLength(30);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Ignore(x => x.PendientesDeIngreso);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.HasOne(x => x.Espacio).WithMany().HasForeignKey(x => x.EspacioId);
        });
    }

    private static void ConfigurarComercial(ModelBuilder b)
    {
        b.Entity<ListaPrecios>(e =>
        {
            e.ToTable("ListaPrecios", "cli", t => t.HasCheckConstraint("CK_ListaPrecios_Descuento", "[Descuento] BETWEEN 0 AND 100"));
            e.Property(x => x.Nombre).HasMaxLength(50);
            e.Property(x => x.Descuento).HasPrecision(5, 2);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        b.Entity<Cliente>(e =>
        {
            e.ToTable("Cliente", "cli", t =>
            {
                t.HasCheckConstraint("CK_Cliente_Tipo", "[Tipo] IN ('Detalle','Mayorista')");
                t.HasCheckConstraint("CK_Cliente_Credito", "[LimiteCredito] >= 0");
            });
            e.Property(x => x.Identificacion).HasMaxLength(20);
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.Correo).HasMaxLength(150);
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.HasIndex(x => x.Identificacion).IsUnique();
        });

        b.Entity<Venta>(e =>
        {
            e.ToTable("Venta", "ven", t =>
            {
                t.HasCheckConstraint("CK_Venta_Estado", "[Estado] IN ('Abierta','Confirmada','Anulada')");
                t.HasCheckConstraint("CK_Venta_Total", "[Total] >= 0");
            });
            e.Property(x => x.Numero).HasMaxLength(20);
            e.Property(x => x.Canal).HasMaxLength(30);
            e.Property(x => x.MetodoPago).HasMaxLength(30);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasIndex(x => x.Numero).IsUnique();
            e.HasIndex(x => x.Fecha);
        });

        b.Entity<VentaDetalle>(e =>
        {
            e.ToTable("VentaDetalle", "ven", t => t.HasCheckConstraint("CK_VentaDetalle_Cantidad", "[Cantidad] > 0"));
        });

        b.Entity<Pedido>(e =>
        {
            e.ToTable("Pedido", "ven", t =>
            {
                t.HasCheckConstraint("CK_Pedido_TipoEntrega", "[TipoEntrega] IN ('Retiro','Domicilio')");
                t.HasCheckConstraint("CK_Pedido_Estado",
                    "[Estado] IN ('Pendiente','Preparación','Listo para retiro','En ruta','Completado','Cancelado')");
            });
            e.Property(x => x.Numero).HasMaxLength(20);
            e.Property(x => x.Origen).HasMaxLength(30);
            e.Property(x => x.TipoEntrega).HasMaxLength(20);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasIndex(x => x.Numero).IsUnique();
        });

        b.Entity<PedidoDetalle>(e =>
        {
            e.ToTable("PedidoDetalle", "ven", t => t.HasCheckConstraint("CK_PedidoDetalle_Cantidad", "[Cantidad] > 0"));
        });

        b.Entity<Entrega>(e =>
        {
            e.ToTable("Entrega", "log", t =>
                t.HasCheckConstraint("CK_Entrega_Estado", "[Estado] IN ('Programada','En ruta','Entregada','Reprogramada','Cancelada')"));
            e.Property(x => x.Direccion).HasMaxLength(250);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.Observacion).HasMaxLength(250);
            e.HasIndex(x => new { x.RepartidorId, x.Fecha });
        });
    }

    private static void ConfigurarFacturacion(ModelBuilder b)
    {
        b.Entity<Factura>(e =>
        {
            e.ToTable("Factura", "fac", t =>
            {
                t.HasCheckConstraint("CK_Factura_Condicion", "[Condicion] IN ('Contado','Crédito')");
                t.HasCheckConstraint("CK_Factura_Saldo", "[Saldo] BETWEEN 0 AND [Total]");
                t.HasCheckConstraint("CK_Factura_Estado", "[EstadoHacienda] IN ('Procesando','Aceptada','Rechazada')");
            });
            e.Property(x => x.Consecutivo).HasMaxLength(20).IsFixedLength();
            e.Property(x => x.Condicion).HasMaxLength(10);
            e.Property(x => x.EstadoHacienda).HasMaxLength(20);
            e.HasIndex(x => x.Consecutivo).IsUnique();
        });

        b.Entity<Pago>(e =>
        {
            e.ToTable("Pago", "fac", t => t.HasCheckConstraint("CK_Pago_Monto", "[Monto] > 0"));
            e.Property(x => x.Metodo).HasMaxLength(30);
            e.Property(x => x.Referencia).HasMaxLength(50);
        });

        b.Entity<Comision>(e =>
        {
            e.ToTable("Comision", "fac", t =>
            {
                t.HasCheckConstraint("CK_Comision_Porcentaje", "[Porcentaje] BETWEEN 0 AND 100");
                t.HasCheckConstraint("CK_Comision_Estado", "[Estado] IN ('Por liquidar','Liquidada')");
            });
            e.Property(x => x.Porcentaje).HasPrecision(5, 2);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Ignore(x => x.Monto);
            e.HasIndex(x => new { x.VendedorId, x.Periodo }).IsUnique();
        });
    }

    private static void ConfigurarMonitoreo(ModelBuilder b)
    {
        b.Entity<Acuario>(e =>
        {
            e.ToTable("Acuario", "ia", t =>
            {
                t.HasCheckConstraint("CK_Acuario_Temperatura", "[TemperaturaMin] < [TemperaturaMax]");
                t.HasCheckConstraint("CK_Acuario_Humedad", "[HumedadMin] < [HumedadMax]");
            });
            e.Property(x => x.Nombre).HasMaxLength(80);
            e.Property(x => x.Ubicacion).HasMaxLength(80);
            e.Property(x => x.TemperaturaMin).HasPrecision(5, 2);
            e.Property(x => x.TemperaturaMax).HasPrecision(5, 2);
            e.Property(x => x.HumedadMin).HasPrecision(5, 2);
            e.Property(x => x.HumedadMax).HasPrecision(5, 2);
        });

        b.Entity<Dispositivo>(e =>
        {
            e.ToTable("Dispositivo", "ia");
            e.Property(x => x.Nombre).HasMaxLength(80);
            e.Property(x => x.Tipo).HasMaxLength(30);
            e.Property(x => x.Error).HasMaxLength(250);
            e.Property(x => x.EstadoLuz).HasMaxLength(20);
            e.HasOne(x => x.Acuario).WithMany(a => a.Dispositivos).HasForeignKey(x => x.AcuarioId);
        });

        b.Entity<LecturaAmbiental>(e =>
        {
            e.ToTable("LecturaAmbiental", "ia");
            e.Property(x => x.Temperatura).HasPrecision(5, 2);
            e.Property(x => x.Humedad).HasPrecision(5, 2);
            e.HasIndex(x => new { x.AcuarioId, x.Fecha });
        });

        b.Entity<FuncionAgente>(e =>
        {
            e.ToTable("FuncionAgente", "ia", t => t.HasCheckConstraint("CK_FuncionAgente_Intervalo", "[IntervaloMinutos] > 0"));
            e.Property(x => x.Codigo).HasMaxLength(20);
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.UltimoResultado).HasMaxLength(30);
            e.HasIndex(x => x.Codigo).IsUnique();
        });

        b.Entity<Sincronizacion>(e =>
        {
            e.ToTable("Sincronizacion", "intg");
            e.Property(x => x.Plataforma).HasMaxLength(30);
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.Entidad).HasMaxLength(50);
            e.Property(x => x.Resultado).HasMaxLength(30);
            e.HasIndex(x => x.Fecha);
        });

        b.Entity<ErrorSincronizacion>(e =>
        {
            e.ToTable("ErrorSincronizacion", "intg");
            e.Property(x => x.Plataforma).HasMaxLength(30);
            e.Property(x => x.Entidad).HasMaxLength(50);
            e.Property(x => x.IdOrigen).HasMaxLength(50);
            e.Property(x => x.Mensaje).HasMaxLength(500);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.HasOne(x => x.Sincronizacion).WithMany(s => s.DetalleErrores).HasForeignKey(x => x.SincronizacionId);
        });
    }
}
