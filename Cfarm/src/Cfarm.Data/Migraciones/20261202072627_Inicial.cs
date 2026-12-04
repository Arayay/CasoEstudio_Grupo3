using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cfarm.Data.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ia");

            migrationBuilder.EnsureSchema(
                name: "inv");

            migrationBuilder.EnsureSchema(
                name: "cli");

            migrationBuilder.EnsureSchema(
                name: "fac");

            migrationBuilder.EnsureSchema(
                name: "pro");

            migrationBuilder.EnsureSchema(
                name: "log");

            migrationBuilder.EnsureSchema(
                name: "intg");

            migrationBuilder.EnsureSchema(
                name: "ven");

            migrationBuilder.EnsureSchema(
                name: "seg");

            migrationBuilder.CreateTable(
                name: "Acuario",
                schema: "ia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TemperaturaMin = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    TemperaturaMax = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HumedadMin = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HumedadMax = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Acuario", x => x.Id);
                    table.CheckConstraint("CK_Acuario_Humedad", "[HumedadMin] < [HumedadMax]");
                    table.CheckConstraint("CK_Acuario_Temperatura", "[TemperaturaMin] < [TemperaturaMax]");
                });

            migrationBuilder.CreateTable(
                name: "Categoria",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EspacioProduccion",
                schema: "pro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EspacioProduccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especie",
                schema: "pro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCientifico = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NombreComun = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DiasEstimados = table.Column<int>(type: "int", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especie", x => x.Id);
                    table.CheckConstraint("CK_Especie_Dias", "[DiasEstimados] > 0");
                });

            migrationBuilder.CreateTable(
                name: "FuncionAgente",
                schema: "ia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IntervaloMinutos = table.Column<int>(type: "int", nullable: false),
                    ProximaEjecucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UltimoResultado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FuncionAgente", x => x.Id);
                    table.CheckConstraint("CK_FuncionAgente_Intervalo", "[IntervaloMinutos] > 0");
                });

            migrationBuilder.CreateTable(
                name: "ListaPrecios",
                schema: "cli",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaPrecios", x => x.Id);
                    table.CheckConstraint("CK_ListaPrecios_Descuento", "[Descuento] BETWEEN 0 AND 100");
                });

            migrationBuilder.CreateTable(
                name: "Proveedor",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                schema: "seg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sincronizacion",
                schema: "intg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Plataforma = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Entidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Procesados = table.Column<int>(type: "int", nullable: false),
                    Errores = table.Column<int>(type: "int", nullable: false),
                    Resultado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sincronizacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ubicacion",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ubicacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dispositivo",
                schema: "ia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcuarioId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Conectado = table.Column<bool>(type: "bit", nullable: false),
                    UltimoReporte = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Error = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EstadoLuz = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dispositivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dispositivo_Acuario_AcuarioId",
                        column: x => x.AcuarioId,
                        principalSchema: "ia",
                        principalTable: "Acuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LecturaAmbiental",
                schema: "ia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Temperatura = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Humedad = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturaAmbiental", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LecturaAmbiental_Acuario_AcuarioId",
                        column: x => x.AcuarioId,
                        principalSchema: "ia",
                        principalTable: "Acuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Producto",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    PrecioDetalle = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ExistenciaMinima = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producto", x => x.Id);
                    table.CheckConstraint("CK_Producto_Costo", "[CostoUnitario] >= 0");
                    table.CheckConstraint("CK_Producto_Minima", "[ExistenciaMinima] >= 0");
                    table.CheckConstraint("CK_Producto_Precio", "[PrecioDetalle] >= 0");
                    table.ForeignKey(
                        name: "FK_Producto_Categoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalSchema: "inv",
                        principalTable: "Categoria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cultivo",
                schema: "pro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EspecieId = table.Column<int>(type: "int", nullable: false),
                    EspacioId = table.Column<int>(type: "int", nullable: false),
                    TipoProduccion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CantidadPlantada = table.Column<int>(type: "int", nullable: false),
                    Perdidas = table.Column<int>(type: "int", nullable: false),
                    Cosechadas = table.Column<int>(type: "int", nullable: false),
                    Ingresadas = table.Column<int>(type: "int", nullable: false),
                    Etapa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cultivo", x => x.Id);
                    table.CheckConstraint("CK_Cultivo_Cantidades", "[CantidadPlantada] > 0 AND [Perdidas] >= 0 AND [Cosechadas] >= 0 AND [Ingresadas] BETWEEN 0 AND [Cosechadas]");
                    table.CheckConstraint("CK_Cultivo_Estado", "[Estado] IN ('En proceso','Finalizado','Cancelado')");
                    table.CheckConstraint("CK_Cultivo_Tipo", "[TipoProduccion] IN ('Única','Continua')");
                    table.ForeignKey(
                        name: "FK_Cultivo_EspacioProduccion_EspacioId",
                        column: x => x.EspacioId,
                        principalSchema: "pro",
                        principalTable: "EspacioProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cultivo_Especie_EspecieId",
                        column: x => x.EspecieId,
                        principalSchema: "pro",
                        principalTable: "Especie",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                schema: "cli",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ListaPreciosId = table.Column<int>(type: "int", nullable: true),
                    LimiteCredito = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.Id);
                    table.CheckConstraint("CK_Cliente_Credito", "[LimiteCredito] >= 0");
                    table.CheckConstraint("CK_Cliente_Tipo", "[Tipo] IN ('Detalle','Mayorista')");
                    table.ForeignKey(
                        name: "FK_Cliente_ListaPrecios_ListaPreciosId",
                        column: x => x.ListaPreciosId,
                        principalSchema: "cli",
                        principalTable: "ListaPrecios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenCompra",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Impuestos = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Transporte = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenCompra", x => x.Id);
                    table.CheckConstraint("CK_OrdenCompra_Estado", "[Estado] IN ('Borrador','Enviada','Parcial','Recibida','Cancelada')");
                    table.ForeignKey(
                        name: "FK_OrdenCompra_Proveedor_ProveedorId",
                        column: x => x.ProveedorId,
                        principalSchema: "inv",
                        principalTable: "Proveedor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                schema: "seg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ClaveHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    IntentosFallidos = table.Column<int>(type: "int", nullable: false),
                    BloqueadoHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UltimoAcceso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.CheckConstraint("CK_Usuario_Intentos", "[IntentosFallidos] >= 0");
                    table.ForeignKey(
                        name: "FK_Usuario_Rol_RolId",
                        column: x => x.RolId,
                        principalSchema: "seg",
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ErrorSincronizacion",
                schema: "intg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SincronizacionId = table.Column<int>(type: "int", nullable: true),
                    Plataforma = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Entidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdOrigen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorSincronizacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ErrorSincronizacion_Sincronizacion_SincronizacionId",
                        column: x => x.SincronizacionId,
                        principalSchema: "intg",
                        principalTable: "Sincronizacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Existencia",
                schema: "inv",
                columns: table => new
                {
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    UbicacionId = table.Column<int>(type: "int", nullable: false),
                    CantidadFisica = table.Column<int>(type: "int", nullable: false),
                    CantidadReservada = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Existencia", x => new { x.ProductoId, x.UbicacionId });
                    table.CheckConstraint("CK_Existencia_Fisica", "[CantidadFisica] >= 0");
                    table.CheckConstraint("CK_Existencia_Reservada", "[CantidadReservada] >= 0");
                    table.ForeignKey(
                        name: "FK_Existencia_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "inv",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Existencia_Ubicacion_UbicacionId",
                        column: x => x.UbicacionId,
                        principalSchema: "inv",
                        principalTable: "Ubicacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pedido",
                schema: "ven",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Origen = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TipoEntrega = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaAcordada = table.Column<DateOnly>(type: "date", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedido", x => x.Id);
                    table.CheckConstraint("CK_Pedido_Estado", "[Estado] IN ('Pendiente','Preparación','Listo para retiro','En ruta','Completado','Cancelado')");
                    table.CheckConstraint("CK_Pedido_TipoEntrega", "[TipoEntrega] IN ('Retiro','Domicilio')");
                    table.ForeignKey(
                        name: "FK_Pedido_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalSchema: "cli",
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenCompraDetalle",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenCompraId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    CantidadRecibida = table.Column<int>(type: "int", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenCompraDetalle", x => x.Id);
                    table.CheckConstraint("CK_OrdenDetalle_Cantidad", "[Cantidad] > 0");
                    table.CheckConstraint("CK_OrdenDetalle_Recibida", "[CantidadRecibida] BETWEEN 0 AND [Cantidad]");
                    table.ForeignKey(
                        name: "FK_OrdenCompraDetalle_OrdenCompra_OrdenCompraId",
                        column: x => x.OrdenCompraId,
                        principalSchema: "inv",
                        principalTable: "OrdenCompra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenCompraDetalle_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "inv",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comision",
                schema: "fac",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VendedorId = table.Column<int>(type: "int", nullable: false),
                    Periodo = table.Column<DateOnly>(type: "date", nullable: false),
                    VentasPagadas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Porcentaje = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comision", x => x.Id);
                    table.CheckConstraint("CK_Comision_Estado", "[Estado] IN ('Por liquidar','Liquidada')");
                    table.CheckConstraint("CK_Comision_Porcentaje", "[Porcentaje] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_Comision_Usuario_VendedorId",
                        column: x => x.VendedorId,
                        principalSchema: "seg",
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoInventario",
                schema: "inv",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    UbicacionId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoInventario", x => x.Id);
                    table.CheckConstraint("CK_Movimiento_Cantidad", "[Cantidad] <> 0");
                    table.ForeignKey(
                        name: "FK_MovimientoInventario_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "inv",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientoInventario_Ubicacion_UbicacionId",
                        column: x => x.UbicacionId,
                        principalSchema: "inv",
                        principalTable: "Ubicacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientoInventario_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalSchema: "seg",
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Venta",
                schema: "ven",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: true),
                    VendedorId = table.Column<int>(type: "int", nullable: true),
                    Canal = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MetodoPago = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Impuesto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venta", x => x.Id);
                    table.CheckConstraint("CK_Venta_Estado", "[Estado] IN ('Abierta','Confirmada','Anulada')");
                    table.CheckConstraint("CK_Venta_Total", "[Total] >= 0");
                    table.ForeignKey(
                        name: "FK_Venta_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalSchema: "cli",
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venta_Usuario_VendedorId",
                        column: x => x.VendedorId,
                        principalSchema: "seg",
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Entrega",
                schema: "log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    RepartidorId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entrega", x => x.Id);
                    table.CheckConstraint("CK_Entrega_Estado", "[Estado] IN ('Programada','En ruta','Entregada','Reprogramada','Cancelada')");
                    table.ForeignKey(
                        name: "FK_Entrega_Pedido_PedidoId",
                        column: x => x.PedidoId,
                        principalSchema: "ven",
                        principalTable: "Pedido",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entrega_Usuario_RepartidorId",
                        column: x => x.RepartidorId,
                        principalSchema: "seg",
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PedidoDetalle",
                schema: "ven",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoDetalle", x => x.Id);
                    table.CheckConstraint("CK_PedidoDetalle_Cantidad", "[Cantidad] > 0");
                    table.ForeignKey(
                        name: "FK_PedidoDetalle_Pedido_PedidoId",
                        column: x => x.PedidoId,
                        principalSchema: "ven",
                        principalTable: "Pedido",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PedidoDetalle_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "inv",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Factura",
                schema: "fac",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Consecutivo = table.Column<string>(type: "nchar(20)", fixedLength: true, maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VentaId = table.Column<int>(type: "int", nullable: true),
                    ClienteId = table.Column<int>(type: "int", nullable: true),
                    Condicion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Saldo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstadoHacienda = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Vencimiento = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factura", x => x.Id);
                    table.CheckConstraint("CK_Factura_Condicion", "[Condicion] IN ('Contado','Crédito')");
                    table.CheckConstraint("CK_Factura_Estado", "[EstadoHacienda] IN ('Procesando','Aceptada','Rechazada')");
                    table.CheckConstraint("CK_Factura_Saldo", "[Saldo] BETWEEN 0 AND [Total]");
                    table.ForeignKey(
                        name: "FK_Factura_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalSchema: "cli",
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Factura_Venta_VentaId",
                        column: x => x.VentaId,
                        principalSchema: "ven",
                        principalTable: "Venta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentaDetalle",
                schema: "ven",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentaDetalle", x => x.Id);
                    table.CheckConstraint("CK_VentaDetalle_Cantidad", "[Cantidad] > 0");
                    table.ForeignKey(
                        name: "FK_VentaDetalle_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "inv",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentaDetalle_Venta_VentaId",
                        column: x => x.VentaId,
                        principalSchema: "ven",
                        principalTable: "Venta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pago",
                schema: "fac",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacturaId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pago", x => x.Id);
                    table.CheckConstraint("CK_Pago_Monto", "[Monto] > 0");
                    table.ForeignKey(
                        name: "FK_Pago_Factura_FacturaId",
                        column: x => x.FacturaId,
                        principalSchema: "fac",
                        principalTable: "Factura",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "ia",
                table: "Acuario",
                columns: new[] { "Id", "Activo", "HumedadMax", "HumedadMin", "Nombre", "TemperaturaMax", "TemperaturaMin", "Ubicacion" },
                values: new object[,]
                {
                    { 1, true, 80m, 55m, "Exhibición principal", 29m, 22m, "Tienda" },
                    { 2, true, 80m, 55m, "Cuarentena", 29m, 22m, "Bodega" },
                    { 3, true, 80m, 55m, "Plantado 120 L", 29m, 22m, "Tienda" },
                    { 4, true, 80m, 55m, "Cría de camarones", 29m, 22m, "Invernadero 1" }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "Categoria",
                columns: new[] { "Id", "Activa", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Plantas" },
                    { 2, true, "Peces" },
                    { 3, true, "Invertebrados" },
                    { 4, true, "Alimentos" },
                    { 5, true, "Aditivos" },
                    { 6, true, "Filtración" },
                    { 7, true, "Iluminación" },
                    { 8, true, "Hardscape" },
                    { 9, true, "Smart" },
                    { 10, true, "Otros" }
                });

            migrationBuilder.InsertData(
                schema: "cli",
                table: "Cliente",
                columns: new[] { "Id", "Activo", "Correo", "Identificacion", "LimiteCredito", "ListaPreciosId", "Nombre", "Telefono", "Tipo" },
                values: new object[,]
                {
                    { 1, true, "maria.f@correo.demo", "1-1234-0567", 0m, null, "María Fernández", "8812-3344", "Detalle" },
                    { 4, true, "jose.r@correo.demo", "2-0456-0789", 0m, null, "José Ramírez", "8701-5566", "Detalle" },
                    { 5, true, "sofia.a@correo.demo", "1-0987-0654", 0m, null, "Sofía Alvarado", "8899-0011", "Detalle" },
                    { 7, false, "r.ugalde@correo.demo", "1-1111-2222", 0m, null, "Ricardo Ugalde", "8600-7788", "Detalle" }
                });

            migrationBuilder.InsertData(
                schema: "intg",
                table: "ErrorSincronizacion",
                columns: new[] { "Id", "Entidad", "Estado", "Fecha", "IdOrigen", "Mensaje", "Plataforma", "SincronizacionId" },
                values: new object[] { 39, "Producto", "Resuelto", new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Unspecified), "SKU PLA-099", "Producto sin equivalente en el catálogo del BackOffice", "Mi Pyme Store", null });

            migrationBuilder.InsertData(
                schema: "pro",
                table: "EspacioProduccion",
                columns: new[] { "Id", "Activo", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { 1, true, "Invernadero 1 · Mesa 1", "Mesa de cultivo" },
                    { 2, true, "Invernadero 1 · Mesa 2", "Mesa de cultivo" },
                    { 3, true, "Sala de propagación", "Propagación" },
                    { 4, true, "Pecera de cultivo emergido", "Pecera" },
                    { 5, false, "Invernadero 2 · Mesa 1", "Mesa de cultivo" }
                });

            migrationBuilder.InsertData(
                schema: "pro",
                table: "Especie",
                columns: new[] { "Id", "Activa", "DiasEstimados", "NombreCientifico", "NombreComun" },
                values: new object[,]
                {
                    { 1, true, 120, "Anubias barteri", "Anubias" },
                    { 2, true, 45, "Bacopa caroliniana", "Bacopa" },
                    { 3, true, 60, "Hydrocotyle tripartita", "Hydrocotyle" },
                    { 4, true, 50, "Alternanthera reineckii", "Alternanthera" },
                    { 5, false, 40, "Hottonia palustris", "Hottonia" }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Factura",
                columns: new[] { "Id", "ClienteId", "Condicion", "Consecutivo", "EstadoHacienda", "Fecha", "Saldo", "Total", "Vencimiento", "VentaId" },
                values: new object[] { 9, null, "Contado", "00100001010000000219", "Rechazada", new DateTime(2026, 10, 26, 12, 0, 0, 0, DateTimeKind.Unspecified), 12000m, 12000m, null, null });

            migrationBuilder.InsertData(
                schema: "ia",
                table: "FuncionAgente",
                columns: new[] { "Id", "Codigo", "Estado", "IntervaloMinutos", "Nombre", "ProximaEjecucion", "UltimoResultado", "Version" },
                values: new object[,]
                {
                    { 1, "LECTURAS", "Validada", 15, "Centralizar lecturas de temperatura y humedad (MOES)", new DateTime(2026, 12, 1, 12, 11, 0, 0, DateTimeKind.Unspecified), "Exitosa", 3 },
                    { 2, "DISPOSITIVOS", "Validada", 30, "Revisar conexión y errores de dispositivos", new DateTime(2026, 12, 1, 12, 24, 0, 0, DateTimeKind.Unspecified), "Con advertencias", 2 },
                    { 3, "CONSOLIDAR", "Validada", 60, "Consolidar información por acuario", new DateTime(2026, 12, 1, 12, 41, 0, 0, DateTimeKind.Unspecified), "Exitosa", 1 },
                    { 4, "TENDENCIAS", "No validada", 360, "Identificar tendencias ambientales", null, "Pendiente", 1 },
                    { 5, "ILUMINACION", "Validada", 15, "Centralizar estados de iluminación", new DateTime(2026, 12, 1, 12, 9, 0, 0, DateTimeKind.Unspecified), "Exitosa", 2 }
                });

            migrationBuilder.InsertData(
                schema: "cli",
                table: "ListaPrecios",
                columns: new[] { "Id", "Descuento", "Nombre" },
                values: new object[,]
                {
                    { 1, 15m, "Mayorista A" },
                    { 2, 10m, "Mayorista B" }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "Proveedor",
                columns: new[] { "Id", "Activo", "Correo", "Identificacion", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "ventas@pacifico.demo", "3-101-200300", "Acuarios del Pacífico S.A.", "2222-1010" },
                    { 2, true, "pedidos@aquatrop.demo", "3-101-400500", "Importadora AquaTrop", "2290-2020" },
                    { 3, true, "info@pecescr.demo", "3-101-600700", "Distribuidora Peces CR", "2440-3030" }
                });

            migrationBuilder.InsertData(
                schema: "seg",
                table: "Rol",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Gestiona catálogos, usuarios, roles y permisos, el agente de IA, las integraciones y los reportes.", "Administrador" },
                    { 2, "Registra producción, inventario, ventas, pedidos y clientes, y consulta entregas.", "Colaborador" },
                    { 3, "Registra ventas, pedidos y reservas, atiende clientes y consulta existencias.", "Vendedor" },
                    { 4, "Consulta las entregas asignadas y actualiza su estado.", "Repartidor" },
                    { 5, "Consulta los movimientos de un producto.", "Encargado de inventario" },
                    { 6, "Genera y consulta facturas electrónicas y registra pagos.", "Usuario de facturación" },
                    { 7, "Consulta cuentas por cobrar y liquida comisiones.", "Usuario financiero" }
                });

            migrationBuilder.InsertData(
                schema: "intg",
                table: "Sincronizacion",
                columns: new[] { "Id", "Entidad", "Errores", "Fecha", "Plataforma", "Procesados", "Resultado", "Tipo" },
                values: new object[,]
                {
                    { 297, "Existencias", 1, new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), "Odoo", 0, "Fallida", "Automática" },
                    { 298, "Pedidos", 0, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Odoo", 3, "Exitosa", "Manual" },
                    { 299, "Existencias", 0, new DateTime(2026, 12, 1, 10, 45, 0, 0, DateTimeKind.Unspecified), "Mi Pyme Store", 38, "Exitosa", "Automática" },
                    { 300, "Clientes mayoristas", 1, new DateTime(2026, 12, 1, 11, 40, 0, 0, DateTimeKind.Unspecified), "Odoo", 12, "Con advertencias", "Automática" },
                    { 301, "Ventas", 0, new DateTime(2026, 12, 1, 11, 45, 0, 0, DateTimeKind.Unspecified), "Mi Pyme Store", 4, "Exitosa", "Automática" }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "Ubicacion",
                columns: new[] { "Id", "Activa", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { 1, true, "Estanque A1", "Estanque" },
                    { 2, true, "Estanque A2", "Estanque" },
                    { 3, true, "Estanque B1", "Estanque" },
                    { 4, true, "Estanque B2", "Estanque" },
                    { 5, true, "Área de venta", "Tienda" },
                    { 6, true, "Bodega", "Bodega" }
                });

            migrationBuilder.InsertData(
                schema: "cli",
                table: "Cliente",
                columns: new[] { "Id", "Activo", "Correo", "Identificacion", "LimiteCredito", "ListaPreciosId", "Nombre", "Telefono", "Tipo" },
                values: new object[,]
                {
                    { 2, true, "compras@arrecife.demo", "3-101-456789", 500000m, 1, "Acuario El Arrecife S.A.", "2255-6677", "Mayorista" },
                    { 3, true, "pedidos@mascotas.demo", "3-101-998877", 300000m, 2, "Mascotas Felices Ltda.", "2440-1122", "Mayorista" },
                    { 6, true, "info@petsc.demo", "3-101-112233", 250000m, 2, "Pet Shop San Carlos", "2460-3344", "Mayorista" }
                });

            migrationBuilder.InsertData(
                schema: "pro",
                table: "Cultivo",
                columns: new[] { "Id", "CantidadPlantada", "Codigo", "Cosechadas", "EspacioId", "EspecieId", "Estado", "Etapa", "FechaInicio", "Ingresadas", "Perdidas", "TipoProduccion" },
                values: new object[,]
                {
                    { 1, 80, "CUL-2026-031", 50, 1, 1, "En proceso", "Listo para venta", new DateOnly(2026, 7, 4), 50, 6, "Continua" },
                    { 2, 60, "CUL-2026-034", 0, 2, 2, "En proceso", "Crecimiento", new DateOnly(2026, 10, 7), 0, 4, "Única" },
                    { 3, 40, "CUL-2026-036", 15, 4, 4, "En proceso", "Listo para venta", new DateOnly(2026, 10, 2), 15, 7, "Continua" },
                    { 4, 50, "CUL-2026-038", 0, 3, 3, "En proceso", "Enraizamiento", new DateOnly(2026, 11, 11), 0, 2, "Única" },
                    { 5, 30, "CUL-2026-039", 0, 2, 4, "En proceso", "Plantado", new DateOnly(2026, 11, 27), 0, 0, "Única" },
                    { 6, 45, "CUL-2026-025", 40, 1, 2, "Finalizado", "Listo para venta", new DateOnly(2026, 8, 3), 32, 5, "Única" },
                    { 7, 25, "CUL-2026-028", 0, 3, 5, "Cancelado", "Enraizamiento", new DateOnly(2026, 9, 2), 0, 25, "Única" }
                });

            migrationBuilder.InsertData(
                schema: "ia",
                table: "Dispositivo",
                columns: new[] { "Id", "AcuarioId", "Conectado", "Error", "EstadoLuz", "Nombre", "Tipo", "UltimoReporte" },
                values: new object[,]
                {
                    { 1, 1, true, null, null, "Sensor MOES T-01", "Sensor MOES", new DateTime(2026, 12, 1, 11, 56, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, true, null, "Encendida", "Luminaria LED principal", "Luminaria", new DateTime(2026, 12, 1, 11, 56, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, true, null, null, "Sensor MOES T-02", "Sensor MOES", new DateTime(2026, 12, 1, 11, 54, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 2, true, null, "Apagada", "Luminaria cuarentena", "Luminaria", new DateTime(2026, 12, 1, 11, 54, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 3, true, null, null, "Sensor MOES T-03", "Sensor MOES", new DateTime(2026, 12, 1, 11, 57, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 3, true, null, "Encendida", "Luminaria plantado", "Luminaria", new DateTime(2026, 12, 1, 11, 57, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 4, false, "Sin respuesta de la aplicación del dispositivo", null, "Sensor MOES T-04", "Sensor MOES", new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 4, true, null, "Encendida", "Luminaria cría", "Luminaria", new DateTime(2026, 12, 1, 11, 52, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "intg",
                table: "ErrorSincronizacion",
                columns: new[] { "Id", "Entidad", "Estado", "Fecha", "IdOrigen", "Mensaje", "Plataforma", "SincronizacionId" },
                values: new object[,]
                {
                    { 40, "Existencias", "Sin resolver", new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), "-", "Tiempo de espera agotado al conectar con el servicio externo", "Odoo", 297 },
                    { 41, "Cliente", "Sin resolver", new DateTime(2026, 12, 1, 11, 40, 0, 0, DateTimeKind.Unspecified), "res.partner/882", "La cédula jurídica ya existe en el BackOffice con otro nombre", "Odoo", 300 }
                });

            migrationBuilder.InsertData(
                schema: "ia",
                table: "LecturaAmbiental",
                columns: new[] { "Id", "AcuarioId", "Fecha", "Humedad", "Temperatura" },
                values: new object[,]
                {
                    { 1L, 1, new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Unspecified), 63.0m, 26.2m },
                    { 2L, 1, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), 62.8m, 26.2m },
                    { 3L, 1, new DateTime(2026, 11, 30, 13, 30, 0, 0, DateTimeKind.Unspecified), 62.3m, 26.2m },
                    { 4L, 1, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Unspecified), 62.2m, 26.7m },
                    { 5L, 1, new DateTime(2026, 11, 30, 14, 30, 0, 0, DateTimeKind.Unspecified), 62.7m, 26.3m },
                    { 6L, 1, new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), 61.5m, 26.4m },
                    { 7L, 1, new DateTime(2026, 11, 30, 15, 30, 0, 0, DateTimeKind.Unspecified), 61.6m, 26.6m },
                    { 8L, 1, new DateTime(2026, 11, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), 61.7m, 26.5m },
                    { 9L, 1, new DateTime(2026, 11, 30, 16, 30, 0, 0, DateTimeKind.Unspecified), 61.3m, 26.6m },
                    { 10L, 1, new DateTime(2026, 11, 30, 17, 0, 0, 0, DateTimeKind.Unspecified), 63.0m, 26.6m },
                    { 11L, 1, new DateTime(2026, 11, 30, 17, 30, 0, 0, DateTimeKind.Unspecified), 62.1m, 26.3m },
                    { 12L, 1, new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), 64.2m, 25.9m },
                    { 13L, 1, new DateTime(2026, 11, 30, 18, 30, 0, 0, DateTimeKind.Unspecified), 63.8m, 26.3m },
                    { 14L, 1, new DateTime(2026, 11, 30, 19, 0, 0, 0, DateTimeKind.Unspecified), 65.4m, 25.5m },
                    { 15L, 1, new DateTime(2026, 11, 30, 19, 30, 0, 0, DateTimeKind.Unspecified), 65.8m, 25.6m },
                    { 16L, 1, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Unspecified), 66.5m, 25.5m },
                    { 17L, 1, new DateTime(2026, 11, 30, 20, 30, 0, 0, DateTimeKind.Unspecified), 65.5m, 25.2m },
                    { 18L, 1, new DateTime(2026, 11, 30, 21, 0, 0, 0, DateTimeKind.Unspecified), 68.2m, 24.9m },
                    { 19L, 1, new DateTime(2026, 11, 30, 21, 30, 0, 0, DateTimeKind.Unspecified), 67.0m, 25.2m },
                    { 20L, 1, new DateTime(2026, 11, 30, 22, 0, 0, 0, DateTimeKind.Unspecified), 70.2m, 24.6m },
                    { 21L, 1, new DateTime(2026, 11, 30, 22, 30, 0, 0, DateTimeKind.Unspecified), 69.3m, 24.7m },
                    { 22L, 1, new DateTime(2026, 11, 30, 23, 0, 0, 0, DateTimeKind.Unspecified), 70.1m, 24.0m },
                    { 23L, 1, new DateTime(2026, 11, 30, 23, 30, 0, 0, DateTimeKind.Unspecified), 71.6m, 23.9m },
                    { 24L, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 71.5m, 23.9m },
                    { 25L, 1, new DateTime(2026, 12, 1, 0, 30, 0, 0, DateTimeKind.Unspecified), 72.8m, 23.7m },
                    { 26L, 1, new DateTime(2026, 12, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), 73.5m, 23.5m },
                    { 27L, 1, new DateTime(2026, 12, 1, 1, 30, 0, 0, DateTimeKind.Unspecified), 72.3m, 23.4m },
                    { 28L, 1, new DateTime(2026, 12, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), 73.8m, 23.5m },
                    { 29L, 1, new DateTime(2026, 12, 1, 2, 30, 0, 0, DateTimeKind.Unspecified), 73.6m, 23.2m },
                    { 30L, 1, new DateTime(2026, 12, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), 74.3m, 23.5m },
                    { 31L, 1, new DateTime(2026, 12, 1, 3, 30, 0, 0, DateTimeKind.Unspecified), 73.0m, 23.2m },
                    { 32L, 1, new DateTime(2026, 12, 1, 4, 0, 0, 0, DateTimeKind.Unspecified), 73.3m, 23.4m },
                    { 33L, 1, new DateTime(2026, 12, 1, 4, 30, 0, 0, DateTimeKind.Unspecified), 74.2m, 23.2m },
                    { 34L, 1, new DateTime(2026, 12, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), 73.1m, 23.4m },
                    { 35L, 1, new DateTime(2026, 12, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), 73.8m, 23.3m },
                    { 36L, 1, new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), 72.3m, 23.8m },
                    { 37L, 1, new DateTime(2026, 12, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), 71.3m, 23.9m },
                    { 38L, 1, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), 70.0m, 24.4m },
                    { 39L, 1, new DateTime(2026, 12, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), 70.1m, 23.9m },
                    { 40L, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 68.6m, 24.7m },
                    { 41L, 1, new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 70.4m, 24.8m },
                    { 42L, 1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 67.8m, 25.0m },
                    { 43L, 1, new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), 67.1m, 25.1m },
                    { 44L, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 65.7m, 25.3m },
                    { 45L, 1, new DateTime(2026, 12, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), 67.0m, 25.4m },
                    { 46L, 1, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 64.8m, 25.8m },
                    { 47L, 1, new DateTime(2026, 12, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), 65.8m, 25.7m },
                    { 48L, 1, new DateTime(2026, 12, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 64.2m, 26.2m },
                    { 49L, 2, new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Unspecified), 64.5m, 25.8m },
                    { 50L, 2, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), 62.5m, 26.7m },
                    { 51L, 2, new DateTime(2026, 11, 30, 13, 30, 0, 0, DateTimeKind.Unspecified), 62.1m, 26.5m },
                    { 52L, 2, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Unspecified), 62.1m, 26.3m },
                    { 53L, 2, new DateTime(2026, 11, 30, 14, 30, 0, 0, DateTimeKind.Unspecified), 62.8m, 26.4m },
                    { 54L, 2, new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), 61.3m, 26.4m },
                    { 55L, 2, new DateTime(2026, 11, 30, 15, 30, 0, 0, DateTimeKind.Unspecified), 62.2m, 26.4m },
                    { 56L, 2, new DateTime(2026, 11, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), 63.2m, 26.6m },
                    { 57L, 2, new DateTime(2026, 11, 30, 16, 30, 0, 0, DateTimeKind.Unspecified), 62.5m, 26.7m },
                    { 58L, 2, new DateTime(2026, 11, 30, 17, 0, 0, 0, DateTimeKind.Unspecified), 62.4m, 26.5m },
                    { 59L, 2, new DateTime(2026, 11, 30, 17, 30, 0, 0, DateTimeKind.Unspecified), 63.8m, 26.4m },
                    { 60L, 2, new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), 62.8m, 26.2m },
                    { 61L, 2, new DateTime(2026, 11, 30, 18, 30, 0, 0, DateTimeKind.Unspecified), 64.6m, 26.0m },
                    { 62L, 2, new DateTime(2026, 11, 30, 19, 0, 0, 0, DateTimeKind.Unspecified), 64.4m, 25.5m },
                    { 63L, 2, new DateTime(2026, 11, 30, 19, 30, 0, 0, DateTimeKind.Unspecified), 64.1m, 25.7m },
                    { 64L, 2, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Unspecified), 66.6m, 25.2m },
                    { 65L, 2, new DateTime(2026, 11, 30, 20, 30, 0, 0, DateTimeKind.Unspecified), 65.6m, 25.4m },
                    { 66L, 2, new DateTime(2026, 11, 30, 21, 0, 0, 0, DateTimeKind.Unspecified), 67.2m, 25.3m },
                    { 67L, 2, new DateTime(2026, 11, 30, 21, 30, 0, 0, DateTimeKind.Unspecified), 67.6m, 24.8m },
                    { 68L, 2, new DateTime(2026, 11, 30, 22, 0, 0, 0, DateTimeKind.Unspecified), 70.1m, 24.5m },
                    { 69L, 2, new DateTime(2026, 11, 30, 22, 30, 0, 0, DateTimeKind.Unspecified), 68.6m, 24.8m },
                    { 70L, 2, new DateTime(2026, 11, 30, 23, 0, 0, 0, DateTimeKind.Unspecified), 71.7m, 23.9m },
                    { 71L, 2, new DateTime(2026, 11, 30, 23, 30, 0, 0, DateTimeKind.Unspecified), 70.5m, 24.4m },
                    { 72L, 2, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 72.9m, 24.1m },
                    { 73L, 2, new DateTime(2026, 12, 1, 0, 30, 0, 0, DateTimeKind.Unspecified), 72.3m, 23.7m },
                    { 74L, 2, new DateTime(2026, 12, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), 73.4m, 23.7m },
                    { 75L, 2, new DateTime(2026, 12, 1, 1, 30, 0, 0, DateTimeKind.Unspecified), 72.8m, 23.4m },
                    { 76L, 2, new DateTime(2026, 12, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), 72.9m, 23.3m },
                    { 77L, 2, new DateTime(2026, 12, 1, 2, 30, 0, 0, DateTimeKind.Unspecified), 74.7m, 23.3m },
                    { 78L, 2, new DateTime(2026, 12, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), 74.6m, 23.7m },
                    { 79L, 2, new DateTime(2026, 12, 1, 3, 30, 0, 0, DateTimeKind.Unspecified), 74.8m, 23.2m },
                    { 80L, 2, new DateTime(2026, 12, 1, 4, 0, 0, 0, DateTimeKind.Unspecified), 73.4m, 23.3m },
                    { 81L, 2, new DateTime(2026, 12, 1, 4, 30, 0, 0, DateTimeKind.Unspecified), 73.9m, 23.5m },
                    { 82L, 2, new DateTime(2026, 12, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), 72.4m, 23.7m },
                    { 83L, 2, new DateTime(2026, 12, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), 73.0m, 23.7m },
                    { 84L, 2, new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), 72.1m, 24.1m },
                    { 85L, 2, new DateTime(2026, 12, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), 73.2m, 23.8m },
                    { 86L, 2, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), 71.1m, 24.2m },
                    { 87L, 2, new DateTime(2026, 12, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), 71.6m, 24.5m },
                    { 88L, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 68.8m, 24.4m },
                    { 89L, 2, new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 68.9m, 24.3m },
                    { 90L, 2, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 68.4m, 25.3m },
                    { 91L, 2, new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), 68.2m, 28.8m },
                    { 92L, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 65.7m, 29.7m },
                    { 93L, 2, new DateTime(2026, 12, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), 67.4m, 30.4m },
                    { 94L, 2, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 64.3m, 31.1m },
                    { 95L, 2, new DateTime(2026, 12, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), 65.1m, 31.2m },
                    { 96L, 2, new DateTime(2026, 12, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 64.6m, 32.1m },
                    { 97L, 3, new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Unspecified), 64.3m, 26.3m },
                    { 98L, 3, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), 62.5m, 26.3m },
                    { 99L, 3, new DateTime(2026, 11, 30, 13, 30, 0, 0, DateTimeKind.Unspecified), 63.4m, 26.4m },
                    { 100L, 3, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Unspecified), 63.0m, 26.4m },
                    { 101L, 3, new DateTime(2026, 11, 30, 14, 30, 0, 0, DateTimeKind.Unspecified), 61.6m, 26.6m },
                    { 102L, 3, new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), 61.5m, 26.5m },
                    { 103L, 3, new DateTime(2026, 11, 30, 15, 30, 0, 0, DateTimeKind.Unspecified), 62.3m, 26.8m },
                    { 104L, 3, new DateTime(2026, 11, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), 62.0m, 26.3m },
                    { 105L, 3, new DateTime(2026, 11, 30, 16, 30, 0, 0, DateTimeKind.Unspecified), 63.0m, 26.7m },
                    { 106L, 3, new DateTime(2026, 11, 30, 17, 0, 0, 0, DateTimeKind.Unspecified), 63.7m, 26.6m },
                    { 107L, 3, new DateTime(2026, 11, 30, 17, 30, 0, 0, DateTimeKind.Unspecified), 62.7m, 26.7m },
                    { 108L, 3, new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), 64.7m, 26.4m },
                    { 109L, 3, new DateTime(2026, 11, 30, 18, 30, 0, 0, DateTimeKind.Unspecified), 63.9m, 25.9m },
                    { 110L, 3, new DateTime(2026, 11, 30, 19, 0, 0, 0, DateTimeKind.Unspecified), 65.3m, 25.6m },
                    { 111L, 3, new DateTime(2026, 11, 30, 19, 30, 0, 0, DateTimeKind.Unspecified), 65.4m, 25.8m },
                    { 112L, 3, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Unspecified), 67.1m, 25.2m },
                    { 113L, 3, new DateTime(2026, 11, 30, 20, 30, 0, 0, DateTimeKind.Unspecified), 66.5m, 25.3m },
                    { 114L, 3, new DateTime(2026, 11, 30, 21, 0, 0, 0, DateTimeKind.Unspecified), 67.4m, 25.1m },
                    { 115L, 3, new DateTime(2026, 11, 30, 21, 30, 0, 0, DateTimeKind.Unspecified), 68.6m, 25.0m },
                    { 116L, 3, new DateTime(2026, 11, 30, 22, 0, 0, 0, DateTimeKind.Unspecified), 69.0m, 24.6m },
                    { 117L, 3, new DateTime(2026, 11, 30, 22, 30, 0, 0, DateTimeKind.Unspecified), 68.7m, 24.8m },
                    { 118L, 3, new DateTime(2026, 11, 30, 23, 0, 0, 0, DateTimeKind.Unspecified), 70.4m, 23.9m },
                    { 119L, 3, new DateTime(2026, 11, 30, 23, 30, 0, 0, DateTimeKind.Unspecified), 70.3m, 24.1m },
                    { 120L, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 71.8m, 23.7m },
                    { 121L, 3, new DateTime(2026, 12, 1, 0, 30, 0, 0, DateTimeKind.Unspecified), 72.2m, 24.1m },
                    { 122L, 3, new DateTime(2026, 12, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), 73.1m, 23.5m },
                    { 123L, 3, new DateTime(2026, 12, 1, 1, 30, 0, 0, DateTimeKind.Unspecified), 73.5m, 23.8m },
                    { 124L, 3, new DateTime(2026, 12, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), 73.5m, 23.8m },
                    { 125L, 3, new DateTime(2026, 12, 1, 2, 30, 0, 0, DateTimeKind.Unspecified), 73.4m, 23.7m },
                    { 126L, 3, new DateTime(2026, 12, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), 74.9m, 23.2m },
                    { 127L, 3, new DateTime(2026, 12, 1, 3, 30, 0, 0, DateTimeKind.Unspecified), 74.2m, 23.5m },
                    { 128L, 3, new DateTime(2026, 12, 1, 4, 0, 0, 0, DateTimeKind.Unspecified), 74.7m, 23.4m },
                    { 129L, 3, new DateTime(2026, 12, 1, 4, 30, 0, 0, DateTimeKind.Unspecified), 73.7m, 23.2m },
                    { 130L, 3, new DateTime(2026, 12, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), 72.8m, 23.8m },
                    { 131L, 3, new DateTime(2026, 12, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), 74.0m, 23.9m },
                    { 132L, 3, new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), 71.3m, 24.1m },
                    { 133L, 3, new DateTime(2026, 12, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), 72.4m, 23.7m },
                    { 134L, 3, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), 71.8m, 23.9m },
                    { 135L, 3, new DateTime(2026, 12, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), 71.4m, 24.1m },
                    { 136L, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 70.5m, 24.7m },
                    { 137L, 3, new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 70.4m, 24.5m },
                    { 138L, 3, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 67.1m, 25.2m },
                    { 139L, 3, new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), 68.3m, 24.9m },
                    { 140L, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 66.8m, 25.1m },
                    { 141L, 3, new DateTime(2026, 12, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), 66.2m, 25.4m },
                    { 142L, 3, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), 64.4m, 25.7m },
                    { 143L, 3, new DateTime(2026, 12, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), 65.3m, 25.9m },
                    { 144L, 3, new DateTime(2026, 12, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 63.4m, 26.2m },
                    { 145L, 4, new DateTime(2026, 11, 30, 12, 30, 0, 0, DateTimeKind.Unspecified), 63.0m, 26.2m },
                    { 146L, 4, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), 63.5m, 26.2m },
                    { 147L, 4, new DateTime(2026, 11, 30, 13, 30, 0, 0, DateTimeKind.Unspecified), 63.8m, 26.3m },
                    { 148L, 4, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Unspecified), 61.2m, 26.5m },
                    { 149L, 4, new DateTime(2026, 11, 30, 14, 30, 0, 0, DateTimeKind.Unspecified), 61.9m, 26.6m },
                    { 150L, 4, new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), 61.4m, 26.4m },
                    { 151L, 4, new DateTime(2026, 11, 30, 15, 30, 0, 0, DateTimeKind.Unspecified), 61.2m, 26.7m },
                    { 152L, 4, new DateTime(2026, 11, 30, 16, 0, 0, 0, DateTimeKind.Unspecified), 61.6m, 26.8m },
                    { 153L, 4, new DateTime(2026, 11, 30, 16, 30, 0, 0, DateTimeKind.Unspecified), 61.6m, 26.6m },
                    { 154L, 4, new DateTime(2026, 11, 30, 17, 0, 0, 0, DateTimeKind.Unspecified), 63.1m, 26.5m },
                    { 155L, 4, new DateTime(2026, 11, 30, 17, 30, 0, 0, DateTimeKind.Unspecified), 62.5m, 26.6m },
                    { 156L, 4, new DateTime(2026, 11, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), 63.6m, 26.2m },
                    { 157L, 4, new DateTime(2026, 11, 30, 18, 30, 0, 0, DateTimeKind.Unspecified), 63.1m, 26.1m },
                    { 158L, 4, new DateTime(2026, 11, 30, 19, 0, 0, 0, DateTimeKind.Unspecified), 65.1m, 26.0m },
                    { 159L, 4, new DateTime(2026, 11, 30, 19, 30, 0, 0, DateTimeKind.Unspecified), 65.3m, 25.8m },
                    { 160L, 4, new DateTime(2026, 11, 30, 20, 0, 0, 0, DateTimeKind.Unspecified), 66.8m, 25.4m },
                    { 161L, 4, new DateTime(2026, 11, 30, 20, 30, 0, 0, DateTimeKind.Unspecified), 66.8m, 25.7m },
                    { 162L, 4, new DateTime(2026, 11, 30, 21, 0, 0, 0, DateTimeKind.Unspecified), 67.6m, 24.8m },
                    { 163L, 4, new DateTime(2026, 11, 30, 21, 30, 0, 0, DateTimeKind.Unspecified), 68.6m, 25.0m },
                    { 164L, 4, new DateTime(2026, 11, 30, 22, 0, 0, 0, DateTimeKind.Unspecified), 69.2m, 24.7m },
                    { 165L, 4, new DateTime(2026, 11, 30, 22, 30, 0, 0, DateTimeKind.Unspecified), 70.1m, 24.6m },
                    { 166L, 4, new DateTime(2026, 11, 30, 23, 0, 0, 0, DateTimeKind.Unspecified), 72.0m, 24.2m },
                    { 167L, 4, new DateTime(2026, 11, 30, 23, 30, 0, 0, DateTimeKind.Unspecified), 71.7m, 24.2m },
                    { 168L, 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 72.1m, 23.6m },
                    { 169L, 4, new DateTime(2026, 12, 1, 0, 30, 0, 0, DateTimeKind.Unspecified), 71.6m, 23.8m },
                    { 170L, 4, new DateTime(2026, 12, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), 73.0m, 23.7m },
                    { 171L, 4, new DateTime(2026, 12, 1, 1, 30, 0, 0, DateTimeKind.Unspecified), 74.1m, 23.3m },
                    { 172L, 4, new DateTime(2026, 12, 1, 2, 0, 0, 0, DateTimeKind.Unspecified), 73.4m, 23.4m },
                    { 173L, 4, new DateTime(2026, 12, 1, 2, 30, 0, 0, DateTimeKind.Unspecified), 74.2m, 23.4m },
                    { 174L, 4, new DateTime(2026, 12, 1, 3, 0, 0, 0, DateTimeKind.Unspecified), 73.2m, 23.3m },
                    { 175L, 4, new DateTime(2026, 12, 1, 3, 30, 0, 0, DateTimeKind.Unspecified), 74.6m, 23.2m },
                    { 176L, 4, new DateTime(2026, 12, 1, 4, 0, 0, 0, DateTimeKind.Unspecified), 74.6m, 23.4m },
                    { 177L, 4, new DateTime(2026, 12, 1, 4, 30, 0, 0, DateTimeKind.Unspecified), 73.8m, 23.7m },
                    { 178L, 4, new DateTime(2026, 12, 1, 5, 0, 0, 0, DateTimeKind.Unspecified), 74.1m, 23.4m },
                    { 179L, 4, new DateTime(2026, 12, 1, 5, 30, 0, 0, DateTimeKind.Unspecified), 73.5m, 23.8m },
                    { 180L, 4, new DateTime(2026, 12, 1, 6, 0, 0, 0, DateTimeKind.Unspecified), 72.9m, 24.0m },
                    { 181L, 4, new DateTime(2026, 12, 1, 6, 30, 0, 0, DateTimeKind.Unspecified), 71.9m, 23.9m },
                    { 182L, 4, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), 70.2m, 23.9m },
                    { 183L, 4, new DateTime(2026, 12, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), 71.3m, 24.4m },
                    { 184L, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 69.7m, 24.8m },
                    { 185L, 4, new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 69.3m, 24.4m },
                    { 186L, 4, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 67.7m, 24.8m }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "OrdenCompra",
                columns: new[] { "Id", "Estado", "Fecha", "Impuestos", "Numero", "ProveedorId", "Subtotal", "Total", "Transporte" },
                values: new object[,]
                {
                    { 1, "Recibida", new DateOnly(2026, 11, 17), 20800.00m, "OC-0045", 1, 160000m, 185400.00m, 4600m },
                    { 2, "Parcial", new DateOnly(2026, 11, 25), 46800.00m, "OC-0046", 2, 360000m, 412750.00m, 5950m },
                    { 3, "Enviada", new DateOnly(2026, 11, 29), 10920.00m, "OC-0047", 3, 84000m, 96300.00m, 1380m },
                    { 4, "Cancelada", new DateOnly(2026, 11, 30), 6500.00m, "OC-0048", 2, 50000m, 58000.00m, 1500m }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "Pedido",
                columns: new[] { "Id", "ClienteId", "Estado", "Fecha", "FechaAcordada", "Numero", "Origen", "TipoEntrega", "Total" },
                values: new object[,]
                {
                    { 115, 1, "Cancelado", new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 11, 28), "P-000115", "Teléfono", "Retiro", 4000m },
                    { 118, 4, "Listo para retiro", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 12, 1), "P-000118", "Tienda física", "Retiro", 8000m },
                    { 119, 5, "En ruta", new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 12, 1), "P-000119", "Mi Pyme Store", "Domicilio", 20500m }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "Producto",
                columns: new[] { "Id", "Activo", "CategoriaId", "Codigo", "CostoUnitario", "ExistenciaMinima", "Nombre", "PrecioDetalle" },
                values: new object[,]
                {
                    { 1, true, 2, "PEZ-001", 950m, 20, "Pez Ancistrus", 2000m },
                    { 2, true, 2, "PEZ-002", 2300m, 10, "Pez Ángel Glow M", 5000m },
                    { 3, true, 2, "PEZ-003", 1600m, 5, "Locha cara de caballo", 3500m },
                    { 4, true, 3, "CAM-001", 1100m, 10, "Neocaridina azul", 2500m },
                    { 5, true, 1, "PLA-001", 1300m, 10, "Anubias barteri", 5000m },
                    { 6, true, 1, "PLA-002", 300m, 10, "Bacopa caroliniana", 1250m },
                    { 7, true, 1, "PLA-003", 800m, 10, "Hydrocotyle tripartita", 3000m },
                    { 8, true, 1, "PLA-004", 320m, 10, "Alternanthera reineckii", 1250m },
                    { 9, true, 4, "ALI-001", 3900m, 12, "Sera Vipachips wafers 100 ml (37 g)", 6250m },
                    { 10, true, 6, "FIL-001", 310000m, 2, "Filtro externo canister en acero 304, 24 L", 474100m },
                    { 11, true, 7, "ILU-001", 47000m, 2, "Week Aqua M300PRO-K lámpara LED RGB+UV 1500 lm", 75300m },
                    { 12, true, 5, "ADI-001", 2200m, 10, "Aquas acondicionador de agua 100 ml", 4000m },
                    { 13, false, 8, "HAR-001", 7600m, 5, "Sustrato orgánico Aqua Soil 1-4 mm, 3 L", 12700m }
                });

            migrationBuilder.InsertData(
                schema: "seg",
                table: "Usuario",
                columns: new[] { "Id", "Activo", "BloqueadoHasta", "ClaveHash", "Correo", "FechaCreacion", "IntentosFallidos", "NombreCompleto", "NombreUsuario", "RolId", "UltimoAcceso" },
                values: new object[,]
                {
                    { 1, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "admin@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Ana Rodríguez", "admin", 1, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "colaborador@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Carlos Jiménez", "colaborador", 2, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "vendedor@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Valeria Solís", "vendedor", 3, new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "repartidor@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Diego Mora", "repartidor", 4, new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "inventario@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Irene Castro", "inventario", 5, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "facturacion@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Fernando Vargas", "facturacion", 6, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, true, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "financiero@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Laura Quesada", "financiero", 7, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, false, null, "PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=", "vendedor2@cfarm.demo", new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Mario Brenes", "vendedor2", 3, new DateTime(2026, 10, 22, 12, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "Venta",
                columns: new[] { "Id", "Canal", "ClienteId", "Descuento", "Estado", "Fecha", "Impuesto", "MetodoPago", "Numero", "Subtotal", "Total", "VendedorId" },
                values: new object[,]
                {
                    { 233, "Mi Pyme Store", 4, 0m, "Confirmada", new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Unspecified), 9583.19m, "Tarjeta", "V-000233", 73716.81m, 83300m, null },
                    { 237, "Mi Pyme Store", 5, 0m, "Confirmada", new DateTime(2026, 11, 30, 11, 0, 0, 0, DateTimeKind.Unspecified), 2933.63m, "Tarjeta", "V-000237", 22566.37m, 25500m, null }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Comision",
                columns: new[] { "Id", "Estado", "Periodo", "Porcentaje", "VendedorId", "VentasPagadas" },
                values: new object[,]
                {
                    { 1, "Liquidada", new DateOnly(2026, 10, 1), 3m, 3, 385900m },
                    { 2, "Liquidada", new DateOnly(2026, 10, 1), 4m, 8, 702450m },
                    { 3, "Por liquidar", new DateOnly(2026, 11, 1), 3m, 3, 412600m },
                    { 4, "Por liquidar", new DateOnly(2026, 11, 1), 4m, 8, 638200m }
                });

            migrationBuilder.InsertData(
                schema: "log",
                table: "Entrega",
                columns: new[] { "Id", "Direccion", "Estado", "Fecha", "Observacion", "PedidoId", "RepartidorId" },
                values: new object[] { 51, "Heredia, San Francisco, 200 m norte del parque", "En ruta", new DateOnly(2026, 12, 1), null, 119, 4 });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "Existencia",
                columns: new[] { "ProductoId", "UbicacionId", "CantidadFisica", "CantidadReservada" },
                values: new object[,]
                {
                    { 1, 1, 120, 20 },
                    { 2, 2, 60, 10 },
                    { 3, 3, 15, 3 },
                    { 4, 4, 8, 8 },
                    { 5, 5, 40, 5 },
                    { 6, 5, 25, 0 },
                    { 7, 5, 12, 4 },
                    { 8, 5, 4, 6 },
                    { 9, 6, 36, 0 },
                    { 10, 6, 7, 1 },
                    { 11, 6, 3, 0 },
                    { 12, 6, 22, 2 }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Factura",
                columns: new[] { "Id", "ClienteId", "Condicion", "Consecutivo", "EstadoHacienda", "Fecha", "Saldo", "Total", "Vencimiento", "VentaId" },
                values: new object[,]
                {
                    { 1, 4, "Contado", "00100001010000000233", "Aceptada", new DateTime(2026, 11, 26, 12, 5, 0, 0, DateTimeKind.Unspecified), 0m, 83300m, null, 233 },
                    { 4, 5, "Contado", "00100001010000000237", "Aceptada", new DateTime(2026, 11, 30, 11, 5, 0, 0, DateTimeKind.Unspecified), 0m, 25500m, null, 237 },
                    { 8, 2, "Crédito", "00100001010000000221", "Aceptada", new DateTime(2026, 10, 27, 12, 0, 0, 0, DateTimeKind.Unspecified), 29180m, 58400m, new DateOnly(2026, 11, 26), null }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "MovimientoInventario",
                columns: new[] { "Id", "Cantidad", "Fecha", "ProductoId", "Referencia", "Tipo", "UbicacionId", "UsuarioId" },
                values: new object[,]
                {
                    { 1L, 48, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Unspecified), 9, "REC-0039", "Entrada por recepción", 6, 1 },
                    { 2L, 30, new DateTime(2026, 11, 16, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, "COS-0021", "Ingreso de cosecha", 5, 2 },
                    { 3L, 150, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "REC-0041", "Entrada por recepción", 1, 1 },
                    { 4L, 15, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Unspecified), 8, "COS-0022", "Ingreso de cosecha", 5, 2 },
                    { 5L, -10, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "TRA-0017", "Traslado (salida)", 1, 2 },
                    { 6L, 10, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "TRA-0017", "Traslado (entrada)", 1, 2 },
                    { 7L, -12, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Unspecified), 9, "V-000228", "Salida por venta", 6, 3 },
                    { 8L, 20, new DateTime(2026, 11, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, "COS-0024", "Ingreso de cosecha", 5, 2 },
                    { 9L, -5, new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "PER-0102", "Pérdida", 1, 2 },
                    { 10L, -6, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Unspecified), 8, "PER-0104", "Pérdida", 5, 2 },
                    { 11L, -12, new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "V-000231", "Salida por venta", 1, 3 },
                    { 12L, -10, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, "V-000236", "Salida por venta", 5, 3 },
                    { 13L, -3, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "AJU-0008", "Ajuste por conteo", 1, 1 },
                    { 14L, -5, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Unspecified), 8, "V-000240", "Salida por venta", 5, 3 },
                    { 15L, -10, new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, "P-000118", "Salida por retiro de pedido", 1, 3 }
                });

            migrationBuilder.InsertData(
                schema: "inv",
                table: "OrdenCompraDetalle",
                columns: new[] { "Id", "Cantidad", "CantidadRecibida", "CostoUnitario", "OrdenCompraId", "ProductoId" },
                values: new object[,]
                {
                    { 1, 60, 60, 950m, 1, 1 },
                    { 2, 10, 10, 3900m, 1, 9 },
                    { 3, 20, 20, 2200m, 1, 12 },
                    { 4, 25, 25, 800m, 1, 7 },
                    { 5, 4, 4, 47000m, 2, 11 },
                    { 6, 40, 40, 2300m, 2, 2 },
                    { 7, 40, 20, 1100m, 2, 4 },
                    { 8, 45, 0, 800m, 2, 7 },
                    { 9, 30, 0, 1600m, 3, 3 },
                    { 10, 45, 0, 800m, 3, 7 },
                    { 11, 10, 0, 2200m, 4, 12 },
                    { 12, 35, 0, 800m, 4, 7 }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "Pedido",
                columns: new[] { "Id", "ClienteId", "Estado", "Fecha", "FechaAcordada", "Numero", "Origen", "TipoEntrega", "Total" },
                values: new object[,]
                {
                    { 116, 3, "Completado", new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 11, 29), "P-000116", "Odoo", "Domicilio", 67500m },
                    { 117, 6, "Pendiente", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 12, 1), "P-000117", "Teléfono", "Domicilio", 38250m },
                    { 120, 2, "Preparación", new DateTime(2026, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2026, 12, 2), "P-000120", "Vendedor en ruta", "Domicilio", 59500m }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "PedidoDetalle",
                columns: new[] { "Id", "Cantidad", "PedidoId", "PrecioUnitario", "ProductoId", "Total" },
                values: new object[,]
                {
                    { 1, 1, 115, 4000m, 12, 4000m },
                    { 6, 4, 118, 2000m, 1, 8000m },
                    { 7, 2, 119, 6250m, 9, 12500m },
                    { 8, 2, 119, 4000m, 12, 8000m }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "Venta",
                columns: new[] { "Id", "Canal", "ClienteId", "Descuento", "Estado", "Fecha", "Impuesto", "MetodoPago", "Numero", "Subtotal", "Total", "VendedorId" },
                values: new object[,]
                {
                    { 234, "Odoo", 3, 16250m, "Confirmada", new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Unspecified), 16825.22m, "Transferencia", "V-000234", 145674.78m, 146250m, 8 },
                    { 235, "Tienda física", 1, 0m, "Anulada", new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Unspecified), 460.18m, "Efectivo", "V-000235", 3539.82m, 4000m, 3 },
                    { 236, "Teléfono", 6, 8400m, "Confirmada", new DateTime(2026, 11, 30, 9, 0, 0, 0, DateTimeKind.Unspecified), 8697.35m, "Crédito", "V-000236", 75302.65m, 75600m, 3 },
                    { 238, "Tienda física", null, 0m, "Abierta", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), 402.65m, "SINPE Móvil", "V-000238", 3097.35m, 3500m, 2 },
                    { 239, "Odoo", 2, 21795m, "Confirmada", new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 14208.54m, "Crédito", "V-000239", 131091.46m, 123505m, 8 },
                    { 240, "Tienda física", 4, 0m, "Confirmada", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 862.83m, "Efectivo", "V-000240", 6637.17m, 7500m, 3 },
                    { 241, "Tienda física", 1, 0m, "Confirmada", new DateTime(2026, 12, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), 1610.62m, "Tarjeta", "V-000241", 12389.38m, 14000m, 3 }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "VentaDetalle",
                columns: new[] { "Id", "Cantidad", "Descuento", "PrecioUnitario", "ProductoId", "Total", "VentaId" },
                values: new object[,]
                {
                    { 1, 1, 0m, 75300m, 11, 75300m, 233 },
                    { 2, 2, 0m, 4000m, 12, 8000m, 233 },
                    { 10, 2, 0m, 6250m, 9, 12500m, 237 },
                    { 11, 3, 0m, 3000m, 7, 9000m, 237 },
                    { 12, 1, 0m, 4000m, 12, 4000m, 237 }
                });

            migrationBuilder.InsertData(
                schema: "log",
                table: "Entrega",
                columns: new[] { "Id", "Direccion", "Estado", "Fecha", "Observacion", "PedidoId", "RepartidorId" },
                values: new object[,]
                {
                    { 49, "Ciudad Quesada, frente a la catedral", "Reprogramada", new DateOnly(2026, 11, 30), "Local cerrado, se reprograma", 117, 4 },
                    { 50, "Alajuela centro, 100 m sur del mercado", "Entregada", new DateOnly(2026, 11, 29), "Recibió: encargado de bodega", 116, 4 },
                    { 52, "Ciudad Quesada, frente a la catedral", "Programada", new DateOnly(2026, 12, 1), null, 117, 4 },
                    { 53, "San José, Escazú, Plaza Comercial local 4", "Programada", new DateOnly(2026, 12, 2), null, 120, 4 }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Factura",
                columns: new[] { "Id", "ClienteId", "Condicion", "Consecutivo", "EstadoHacienda", "Fecha", "Saldo", "Total", "Vencimiento", "VentaId" },
                values: new object[,]
                {
                    { 2, 3, "Contado", "00100001010000000234", "Aceptada", new DateTime(2026, 11, 28, 12, 5, 0, 0, DateTimeKind.Unspecified), 0m, 146250m, null, 234 },
                    { 3, 6, "Crédito", "00100001010000000236", "Aceptada", new DateTime(2026, 11, 30, 9, 5, 0, 0, DateTimeKind.Unspecified), 75600m, 75600m, new DateOnly(2026, 12, 30), 236 },
                    { 5, 2, "Crédito", "00100001010000000239", "Procesando", new DateTime(2026, 12, 1, 9, 5, 0, 0, DateTimeKind.Unspecified), 123505m, 123505m, new DateOnly(2026, 12, 31), 239 },
                    { 6, 4, "Contado", "00100001010000000240", "Aceptada", new DateTime(2026, 12, 1, 10, 5, 0, 0, DateTimeKind.Unspecified), 0m, 7500m, null, 240 },
                    { 7, 1, "Contado", "00100001010000000241", "Aceptada", new DateTime(2026, 12, 1, 11, 35, 0, 0, DateTimeKind.Unspecified), 0m, 14000m, null, 241 }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Pago",
                columns: new[] { "Id", "FacturaId", "Fecha", "Metodo", "Monto", "Referencia" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 26, 12, 5, 0, 0, DateTimeKind.Unspecified), "Tarjeta", 83300m, null },
                    { 3, 4, new DateTime(2026, 11, 30, 11, 5, 0, 0, DateTimeKind.Unspecified), "Tarjeta", 25500m, null },
                    { 6, 8, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Unspecified), "Transferencia", 29220m, "TRF-88213" }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "PedidoDetalle",
                columns: new[] { "Id", "Cantidad", "PedidoId", "PrecioUnitario", "ProductoId", "Total" },
                values: new object[,]
                {
                    { 2, 10, 116, 5000m, 2, 45000m },
                    { 3, 10, 116, 2500m, 4, 22500m },
                    { 4, 6, 117, 5000m, 5, 27000m },
                    { 5, 10, 117, 1250m, 6, 11250m },
                    { 9, 20, 120, 2000m, 1, 34000m },
                    { 10, 10, 120, 3000m, 7, 25500m }
                });

            migrationBuilder.InsertData(
                schema: "ven",
                table: "VentaDetalle",
                columns: new[] { "Id", "Cantidad", "Descuento", "PrecioUnitario", "ProductoId", "Total", "VentaId" },
                values: new object[,]
                {
                    { 3, 20, 10000m, 5000m, 2, 90000m, 234 },
                    { 4, 15, 3750m, 2500m, 4, 33750m, 234 },
                    { 5, 4, 2500m, 6250m, 9, 22500m, 234 },
                    { 6, 1, 0m, 4000m, 12, 4000m, 235 },
                    { 7, 10, 5000m, 5000m, 5, 45000m, 236 },
                    { 8, 12, 2400m, 2000m, 1, 21600m, 236 },
                    { 9, 8, 1000m, 1250m, 6, 9000m, 236 },
                    { 13, 1, 0m, 3500m, 3, 3500m, 238 },
                    { 14, 20, 6000m, 2000m, 1, 34000m, 239 },
                    { 15, 6, 4500m, 5000m, 5, 25500m, 239 },
                    { 16, 1, 11295m, 75300m, 11, 64005m, 239 },
                    { 17, 5, 0m, 1250m, 8, 6250m, 240 },
                    { 18, 1, 0m, 1250m, 6, 1250m, 240 },
                    { 19, 2, 0m, 5000m, 5, 10000m, 241 },
                    { 20, 1, 0m, 4000m, 12, 4000m, 241 }
                });

            migrationBuilder.InsertData(
                schema: "fac",
                table: "Pago",
                columns: new[] { "Id", "FacturaId", "Fecha", "Metodo", "Monto", "Referencia" },
                values: new object[,]
                {
                    { 2, 2, new DateTime(2026, 11, 28, 12, 5, 0, 0, DateTimeKind.Unspecified), "Transferencia", 146250m, null },
                    { 4, 6, new DateTime(2026, 12, 1, 10, 5, 0, 0, DateTimeKind.Unspecified), "Efectivo", 7500m, null },
                    { 5, 7, new DateTime(2026, 12, 1, 11, 35, 0, 0, DateTimeKind.Unspecified), "Tarjeta", 14000m, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_Nombre",
                schema: "inv",
                table: "Categoria",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Identificacion",
                schema: "cli",
                table: "Cliente",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_ListaPreciosId",
                schema: "cli",
                table: "Cliente",
                column: "ListaPreciosId");

            migrationBuilder.CreateIndex(
                name: "IX_Comision_VendedorId_Periodo",
                schema: "fac",
                table: "Comision",
                columns: new[] { "VendedorId", "Periodo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cultivo_Codigo",
                schema: "pro",
                table: "Cultivo",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cultivo_EspacioId",
                schema: "pro",
                table: "Cultivo",
                column: "EspacioId");

            migrationBuilder.CreateIndex(
                name: "IX_Cultivo_EspecieId",
                schema: "pro",
                table: "Cultivo",
                column: "EspecieId");

            migrationBuilder.CreateIndex(
                name: "IX_Dispositivo_AcuarioId",
                schema: "ia",
                table: "Dispositivo",
                column: "AcuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_PedidoId",
                schema: "log",
                table: "Entrega",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Entrega_RepartidorId_Fecha",
                schema: "log",
                table: "Entrega",
                columns: new[] { "RepartidorId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_ErrorSincronizacion_SincronizacionId",
                schema: "intg",
                table: "ErrorSincronizacion",
                column: "SincronizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EspacioProduccion_Nombre",
                schema: "pro",
                table: "EspacioProduccion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Especie_NombreCientifico",
                schema: "pro",
                table: "Especie",
                column: "NombreCientifico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Existencia_UbicacionId",
                schema: "inv",
                table: "Existencia",
                column: "UbicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Factura_ClienteId",
                schema: "fac",
                table: "Factura",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Factura_Consecutivo",
                schema: "fac",
                table: "Factura",
                column: "Consecutivo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Factura_VentaId",
                schema: "fac",
                table: "Factura",
                column: "VentaId");

            migrationBuilder.CreateIndex(
                name: "IX_FuncionAgente_Codigo",
                schema: "ia",
                table: "FuncionAgente",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LecturaAmbiental_AcuarioId_Fecha",
                schema: "ia",
                table: "LecturaAmbiental",
                columns: new[] { "AcuarioId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_ListaPrecios_Nombre",
                schema: "cli",
                table: "ListaPrecios",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoInventario_ProductoId_Fecha",
                schema: "inv",
                table: "MovimientoInventario",
                columns: new[] { "ProductoId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoInventario_UbicacionId",
                schema: "inv",
                table: "MovimientoInventario",
                column: "UbicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoInventario_UsuarioId",
                schema: "inv",
                table: "MovimientoInventario",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_Numero",
                schema: "inv",
                table: "OrdenCompra",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_ProveedorId",
                schema: "inv",
                table: "OrdenCompra",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompraDetalle_OrdenCompraId",
                schema: "inv",
                table: "OrdenCompraDetalle",
                column: "OrdenCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompraDetalle_ProductoId",
                schema: "inv",
                table: "OrdenCompraDetalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_FacturaId",
                schema: "fac",
                table: "Pago",
                column: "FacturaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_ClienteId",
                schema: "ven",
                table: "Pedido",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_Numero",
                schema: "ven",
                table: "Pedido",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidoDetalle_PedidoId",
                schema: "ven",
                table: "PedidoDetalle",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoDetalle_ProductoId",
                schema: "ven",
                table: "PedidoDetalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_CategoriaId",
                schema: "inv",
                table: "Producto",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Producto_Codigo",
                schema: "inv",
                table: "Producto",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Identificacion",
                schema: "inv",
                table: "Proveedor",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rol_Nombre",
                schema: "seg",
                table: "Rol",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sincronizacion_Fecha",
                schema: "intg",
                table: "Sincronizacion",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_Ubicacion_Nombre",
                schema: "inv",
                table: "Ubicacion",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Correo",
                schema: "seg",
                table: "Usuario",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_NombreUsuario",
                schema: "seg",
                table: "Usuario",
                column: "NombreUsuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_RolId",
                schema: "seg",
                table: "Usuario",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_ClienteId",
                schema: "ven",
                table: "Venta",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_Fecha",
                schema: "ven",
                table: "Venta",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_Venta_Numero",
                schema: "ven",
                table: "Venta",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Venta_VendedorId",
                schema: "ven",
                table: "Venta",
                column: "VendedorId");

            migrationBuilder.CreateIndex(
                name: "IX_VentaDetalle_ProductoId",
                schema: "ven",
                table: "VentaDetalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_VentaDetalle_VentaId",
                schema: "ven",
                table: "VentaDetalle",
                column: "VentaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comision",
                schema: "fac");

            migrationBuilder.DropTable(
                name: "Cultivo",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "Dispositivo",
                schema: "ia");

            migrationBuilder.DropTable(
                name: "Entrega",
                schema: "log");

            migrationBuilder.DropTable(
                name: "ErrorSincronizacion",
                schema: "intg");

            migrationBuilder.DropTable(
                name: "Existencia",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "FuncionAgente",
                schema: "ia");

            migrationBuilder.DropTable(
                name: "LecturaAmbiental",
                schema: "ia");

            migrationBuilder.DropTable(
                name: "MovimientoInventario",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "OrdenCompraDetalle",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "Pago",
                schema: "fac");

            migrationBuilder.DropTable(
                name: "PedidoDetalle",
                schema: "ven");

            migrationBuilder.DropTable(
                name: "VentaDetalle",
                schema: "ven");

            migrationBuilder.DropTable(
                name: "EspacioProduccion",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "Especie",
                schema: "pro");

            migrationBuilder.DropTable(
                name: "Sincronizacion",
                schema: "intg");

            migrationBuilder.DropTable(
                name: "Acuario",
                schema: "ia");

            migrationBuilder.DropTable(
                name: "Ubicacion",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "OrdenCompra",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "Factura",
                schema: "fac");

            migrationBuilder.DropTable(
                name: "Pedido",
                schema: "ven");

            migrationBuilder.DropTable(
                name: "Producto",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "Proveedor",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "Venta",
                schema: "ven");

            migrationBuilder.DropTable(
                name: "Categoria",
                schema: "inv");

            migrationBuilder.DropTable(
                name: "Cliente",
                schema: "cli");

            migrationBuilder.DropTable(
                name: "Usuario",
                schema: "seg");

            migrationBuilder.DropTable(
                name: "ListaPrecios",
                schema: "cli");

            migrationBuilder.DropTable(
                name: "Rol",
                schema: "seg");
        }
    }
}
