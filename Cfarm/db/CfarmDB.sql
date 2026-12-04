IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF SCHEMA_ID(N'ia') IS NULL EXEC(N'CREATE SCHEMA [ia];');

IF SCHEMA_ID(N'inv') IS NULL EXEC(N'CREATE SCHEMA [inv];');

IF SCHEMA_ID(N'cli') IS NULL EXEC(N'CREATE SCHEMA [cli];');

IF SCHEMA_ID(N'fac') IS NULL EXEC(N'CREATE SCHEMA [fac];');

IF SCHEMA_ID(N'pro') IS NULL EXEC(N'CREATE SCHEMA [pro];');

IF SCHEMA_ID(N'log') IS NULL EXEC(N'CREATE SCHEMA [log];');

IF SCHEMA_ID(N'intg') IS NULL EXEC(N'CREATE SCHEMA [intg];');

IF SCHEMA_ID(N'ven') IS NULL EXEC(N'CREATE SCHEMA [ven];');

IF SCHEMA_ID(N'seg') IS NULL EXEC(N'CREATE SCHEMA [seg];');

CREATE TABLE [ia].[Acuario] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(80) NOT NULL,
    [Ubicacion] nvarchar(80) NOT NULL,
    [TemperaturaMin] decimal(5,2) NOT NULL,
    [TemperaturaMax] decimal(5,2) NOT NULL,
    [HumedadMin] decimal(5,2) NOT NULL,
    [HumedadMax] decimal(5,2) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Acuario] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Acuario_Humedad] CHECK ([HumedadMin] < [HumedadMax]),
    CONSTRAINT [CK_Acuario_Temperatura] CHECK ([TemperaturaMin] < [TemperaturaMax])
);

CREATE TABLE [inv].[Categoria] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(60) NOT NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Categoria] PRIMARY KEY ([Id])
);

CREATE TABLE [pro].[EspacioProduccion] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(80) NOT NULL,
    [Tipo] nvarchar(30) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_EspacioProduccion] PRIMARY KEY ([Id])
);

CREATE TABLE [pro].[Especie] (
    [Id] int NOT NULL IDENTITY,
    [NombreCientifico] nvarchar(120) NOT NULL,
    [NombreComun] nvarchar(80) NOT NULL,
    [DiasEstimados] int NOT NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Especie] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Especie_Dias] CHECK ([DiasEstimados] > 0)
);

CREATE TABLE [ia].[FuncionAgente] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(150) NOT NULL,
    [Version] int NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    [IntervaloMinutos] int NOT NULL,
    [ProximaEjecucion] datetime2 NULL,
    [UltimoResultado] nvarchar(30) NULL,
    CONSTRAINT [PK_FuncionAgente] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_FuncionAgente_Intervalo] CHECK ([IntervaloMinutos] > 0)
);

CREATE TABLE [cli].[ListaPrecios] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(50) NOT NULL,
    [Descuento] decimal(5,2) NOT NULL,
    CONSTRAINT [PK_ListaPrecios] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ListaPrecios_Descuento] CHECK ([Descuento] BETWEEN 0 AND 100)
);

CREATE TABLE [inv].[Proveedor] (
    [Id] int NOT NULL IDENTITY,
    [Identificacion] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(150) NOT NULL,
    [Telefono] nvarchar(20) NULL,
    [Correo] nvarchar(150) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Proveedor] PRIMARY KEY ([Id])
);

CREATE TABLE [seg].[Rol] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(50) NOT NULL,
    [Descripcion] nvarchar(300) NOT NULL,
    CONSTRAINT [PK_Rol] PRIMARY KEY ([Id])
);

CREATE TABLE [intg].[Sincronizacion] (
    [Id] int NOT NULL IDENTITY,
    [Plataforma] nvarchar(30) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Tipo] nvarchar(20) NOT NULL,
    [Entidad] nvarchar(50) NOT NULL,
    [Procesados] int NOT NULL,
    [Errores] int NOT NULL,
    [Resultado] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_Sincronizacion] PRIMARY KEY ([Id])
);

CREATE TABLE [inv].[Ubicacion] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(60) NOT NULL,
    [Tipo] nvarchar(30) NOT NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Ubicacion] PRIMARY KEY ([Id])
);

CREATE TABLE [ia].[Dispositivo] (
    [Id] int NOT NULL IDENTITY,
    [AcuarioId] int NOT NULL,
    [Nombre] nvarchar(80) NOT NULL,
    [Tipo] nvarchar(30) NOT NULL,
    [Conectado] bit NOT NULL,
    [UltimoReporte] datetime2 NULL,
    [Error] nvarchar(250) NULL,
    [EstadoLuz] nvarchar(20) NULL,
    CONSTRAINT [PK_Dispositivo] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Dispositivo_Acuario_AcuarioId] FOREIGN KEY ([AcuarioId]) REFERENCES [ia].[Acuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ia].[LecturaAmbiental] (
    [Id] bigint NOT NULL IDENTITY,
    [AcuarioId] int NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Temperatura] decimal(5,2) NOT NULL,
    [Humedad] decimal(5,2) NOT NULL,
    CONSTRAINT [PK_LecturaAmbiental] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LecturaAmbiental_Acuario_AcuarioId] FOREIGN KEY ([AcuarioId]) REFERENCES [ia].[Acuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [inv].[Producto] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(150) NOT NULL,
    [CategoriaId] int NOT NULL,
    [PrecioDetalle] decimal(18,2) NOT NULL,
    [CostoUnitario] decimal(18,2) NOT NULL,
    [ExistenciaMinima] int NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Producto] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Producto_Costo] CHECK ([CostoUnitario] >= 0),
    CONSTRAINT [CK_Producto_Minima] CHECK ([ExistenciaMinima] >= 0),
    CONSTRAINT [CK_Producto_Precio] CHECK ([PrecioDetalle] >= 0),
    CONSTRAINT [FK_Producto_Categoria_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [inv].[Categoria] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [pro].[Cultivo] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(20) NOT NULL,
    [EspecieId] int NOT NULL,
    [EspacioId] int NOT NULL,
    [TipoProduccion] nvarchar(10) NOT NULL,
    [CantidadPlantada] int NOT NULL,
    [Perdidas] int NOT NULL,
    [Cosechadas] int NOT NULL,
    [Ingresadas] int NOT NULL,
    [Etapa] nvarchar(30) NOT NULL,
    [FechaInicio] date NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Cultivo] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Cultivo_Cantidades] CHECK ([CantidadPlantada] > 0 AND [Perdidas] >= 0 AND [Cosechadas] >= 0 AND [Ingresadas] BETWEEN 0 AND [Cosechadas]),
    CONSTRAINT [CK_Cultivo_Estado] CHECK ([Estado] IN ('En proceso','Finalizado','Cancelado')),
    CONSTRAINT [CK_Cultivo_Tipo] CHECK ([TipoProduccion] IN ('Única','Continua')),
    CONSTRAINT [FK_Cultivo_EspacioProduccion_EspacioId] FOREIGN KEY ([EspacioId]) REFERENCES [pro].[EspacioProduccion] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Cultivo_Especie_EspecieId] FOREIGN KEY ([EspecieId]) REFERENCES [pro].[Especie] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [cli].[Cliente] (
    [Id] int NOT NULL IDENTITY,
    [Identificacion] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(150) NOT NULL,
    [Telefono] nvarchar(20) NULL,
    [Correo] nvarchar(150) NULL,
    [Tipo] nvarchar(20) NOT NULL,
    [ListaPreciosId] int NULL,
    [LimiteCredito] decimal(18,2) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Cliente] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Cliente_Credito] CHECK ([LimiteCredito] >= 0),
    CONSTRAINT [CK_Cliente_Tipo] CHECK ([Tipo] IN ('Detalle','Mayorista')),
    CONSTRAINT [FK_Cliente_ListaPrecios_ListaPreciosId] FOREIGN KEY ([ListaPreciosId]) REFERENCES [cli].[ListaPrecios] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [inv].[OrdenCompra] (
    [Id] int NOT NULL IDENTITY,
    [Numero] nvarchar(20) NOT NULL,
    [Fecha] date NOT NULL,
    [ProveedorId] int NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [Impuestos] decimal(18,2) NOT NULL,
    [Transporte] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_OrdenCompra] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_OrdenCompra_Estado] CHECK ([Estado] IN ('Borrador','Enviada','Parcial','Recibida','Cancelada')),
    CONSTRAINT [FK_OrdenCompra_Proveedor_ProveedorId] FOREIGN KEY ([ProveedorId]) REFERENCES [inv].[Proveedor] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [seg].[Usuario] (
    [Id] int NOT NULL IDENTITY,
    [NombreUsuario] nvarchar(50) NOT NULL,
    [NombreCompleto] nvarchar(100) NOT NULL,
    [Correo] nvarchar(150) NOT NULL,
    [ClaveHash] nvarchar(200) NOT NULL,
    [RolId] int NOT NULL,
    [Activo] bit NOT NULL,
    [IntentosFallidos] int NOT NULL,
    [BloqueadoHasta] datetime2 NULL,
    [UltimoAcceso] datetime2 NULL,
    [FechaCreacion] datetime2 NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT [PK_Usuario] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Usuario_Intentos] CHECK ([IntentosFallidos] >= 0),
    CONSTRAINT [FK_Usuario_Rol_RolId] FOREIGN KEY ([RolId]) REFERENCES [seg].[Rol] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [intg].[ErrorSincronizacion] (
    [Id] int NOT NULL IDENTITY,
    [SincronizacionId] int NULL,
    [Plataforma] nvarchar(30) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Entidad] nvarchar(50) NOT NULL,
    [IdOrigen] nvarchar(50) NOT NULL,
    [Mensaje] nvarchar(500) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_ErrorSincronizacion] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ErrorSincronizacion_Sincronizacion_SincronizacionId] FOREIGN KEY ([SincronizacionId]) REFERENCES [intg].[Sincronizacion] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [inv].[Existencia] (
    [ProductoId] int NOT NULL,
    [UbicacionId] int NOT NULL,
    [CantidadFisica] int NOT NULL,
    [CantidadReservada] int NOT NULL,
    CONSTRAINT [PK_Existencia] PRIMARY KEY ([ProductoId], [UbicacionId]),
    CONSTRAINT [CK_Existencia_Fisica] CHECK ([CantidadFisica] >= 0),
    CONSTRAINT [CK_Existencia_Reservada] CHECK ([CantidadReservada] >= 0),
    CONSTRAINT [FK_Existencia_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [inv].[Producto] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Existencia_Ubicacion_UbicacionId] FOREIGN KEY ([UbicacionId]) REFERENCES [inv].[Ubicacion] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ven].[Pedido] (
    [Id] int NOT NULL IDENTITY,
    [Numero] nvarchar(20) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [ClienteId] int NOT NULL,
    [Origen] nvarchar(30) NOT NULL,
    [TipoEntrega] nvarchar(20) NOT NULL,
    [FechaAcordada] date NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Pedido] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Pedido_Estado] CHECK ([Estado] IN ('Pendiente','Preparación','Listo para retiro','En ruta','Completado','Cancelado')),
    CONSTRAINT [CK_Pedido_TipoEntrega] CHECK ([TipoEntrega] IN ('Retiro','Domicilio')),
    CONSTRAINT [FK_Pedido_Cliente_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [cli].[Cliente] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [inv].[OrdenCompraDetalle] (
    [Id] int NOT NULL IDENTITY,
    [OrdenCompraId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [CantidadRecibida] int NOT NULL,
    [CostoUnitario] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrdenCompraDetalle] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_OrdenDetalle_Cantidad] CHECK ([Cantidad] > 0),
    CONSTRAINT [CK_OrdenDetalle_Recibida] CHECK ([CantidadRecibida] BETWEEN 0 AND [Cantidad]),
    CONSTRAINT [FK_OrdenCompraDetalle_OrdenCompra_OrdenCompraId] FOREIGN KEY ([OrdenCompraId]) REFERENCES [inv].[OrdenCompra] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrdenCompraDetalle_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [inv].[Producto] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [fac].[Comision] (
    [Id] int NOT NULL IDENTITY,
    [VendedorId] int NOT NULL,
    [Periodo] date NOT NULL,
    [VentasPagadas] decimal(18,2) NOT NULL,
    [Porcentaje] decimal(5,2) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Comision] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Comision_Estado] CHECK ([Estado] IN ('Por liquidar','Liquidada')),
    CONSTRAINT [CK_Comision_Porcentaje] CHECK ([Porcentaje] BETWEEN 0 AND 100),
    CONSTRAINT [FK_Comision_Usuario_VendedorId] FOREIGN KEY ([VendedorId]) REFERENCES [seg].[Usuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [inv].[MovimientoInventario] (
    [Id] bigint NOT NULL IDENTITY,
    [Fecha] datetime2 NOT NULL,
    [ProductoId] int NOT NULL,
    [UbicacionId] int NOT NULL,
    [Tipo] nvarchar(40) NOT NULL,
    [Cantidad] int NOT NULL,
    [Referencia] nvarchar(30) NOT NULL,
    [UsuarioId] int NOT NULL,
    CONSTRAINT [PK_MovimientoInventario] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Movimiento_Cantidad] CHECK ([Cantidad] <> 0),
    CONSTRAINT [FK_MovimientoInventario_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [inv].[Producto] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MovimientoInventario_Ubicacion_UbicacionId] FOREIGN KEY ([UbicacionId]) REFERENCES [inv].[Ubicacion] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MovimientoInventario_Usuario_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [seg].[Usuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ven].[Venta] (
    [Id] int NOT NULL IDENTITY,
    [Numero] nvarchar(20) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [ClienteId] int NULL,
    [VendedorId] int NULL,
    [Canal] nvarchar(30) NOT NULL,
    [MetodoPago] nvarchar(30) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [Descuento] decimal(18,2) NOT NULL,
    [Impuesto] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_Venta] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Venta_Estado] CHECK ([Estado] IN ('Abierta','Confirmada','Anulada')),
    CONSTRAINT [CK_Venta_Total] CHECK ([Total] >= 0),
    CONSTRAINT [FK_Venta_Cliente_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [cli].[Cliente] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Venta_Usuario_VendedorId] FOREIGN KEY ([VendedorId]) REFERENCES [seg].[Usuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [log].[Entrega] (
    [Id] int NOT NULL IDENTITY,
    [PedidoId] int NOT NULL,
    [Direccion] nvarchar(250) NOT NULL,
    [Fecha] date NOT NULL,
    [RepartidorId] int NOT NULL,
    [Estado] nvarchar(20) NOT NULL,
    [Observacion] nvarchar(250) NULL,
    CONSTRAINT [PK_Entrega] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Entrega_Estado] CHECK ([Estado] IN ('Programada','En ruta','Entregada','Reprogramada','Cancelada')),
    CONSTRAINT [FK_Entrega_Pedido_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [ven].[Pedido] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Entrega_Usuario_RepartidorId] FOREIGN KEY ([RepartidorId]) REFERENCES [seg].[Usuario] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ven].[PedidoDetalle] (
    [Id] int NOT NULL IDENTITY,
    [PedidoId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [PrecioUnitario] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PedidoDetalle] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_PedidoDetalle_Cantidad] CHECK ([Cantidad] > 0),
    CONSTRAINT [FK_PedidoDetalle_Pedido_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [ven].[Pedido] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PedidoDetalle_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [inv].[Producto] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [fac].[Factura] (
    [Id] int NOT NULL IDENTITY,
    [Consecutivo] nchar(20) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [VentaId] int NULL,
    [ClienteId] int NULL,
    [Condicion] nvarchar(10) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Saldo] decimal(18,2) NOT NULL,
    [EstadoHacienda] nvarchar(20) NOT NULL,
    [Vencimiento] date NULL,
    CONSTRAINT [PK_Factura] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Factura_Condicion] CHECK ([Condicion] IN ('Contado','Crédito')),
    CONSTRAINT [CK_Factura_Estado] CHECK ([EstadoHacienda] IN ('Procesando','Aceptada','Rechazada')),
    CONSTRAINT [CK_Factura_Saldo] CHECK ([Saldo] BETWEEN 0 AND [Total]),
    CONSTRAINT [FK_Factura_Cliente_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [cli].[Cliente] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Factura_Venta_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [ven].[Venta] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ven].[VentaDetalle] (
    [Id] int NOT NULL IDENTITY,
    [VentaId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [PrecioUnitario] decimal(18,2) NOT NULL,
    [Descuento] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_VentaDetalle] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_VentaDetalle_Cantidad] CHECK ([Cantidad] > 0),
    CONSTRAINT [FK_VentaDetalle_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [inv].[Producto] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VentaDetalle_Venta_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [ven].[Venta] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [fac].[Pago] (
    [Id] int NOT NULL IDENTITY,
    [FacturaId] int NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Monto] decimal(18,2) NOT NULL,
    [Metodo] nvarchar(30) NOT NULL,
    [Referencia] nvarchar(50) NULL,
    CONSTRAINT [PK_Pago] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Pago_Monto] CHECK ([Monto] > 0),
    CONSTRAINT [FK_Pago_Factura_FacturaId] FOREIGN KEY ([FacturaId]) REFERENCES [fac].[Factura] ([Id]) ON DELETE NO ACTION
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'HumedadMax', N'HumedadMin', N'Nombre', N'TemperaturaMax', N'TemperaturaMin', N'Ubicacion') AND [object_id] = OBJECT_ID(N'[ia].[Acuario]'))
    SET IDENTITY_INSERT [ia].[Acuario] ON;
INSERT INTO [ia].[Acuario] ([Id], [Activo], [HumedadMax], [HumedadMin], [Nombre], [TemperaturaMax], [TemperaturaMin], [Ubicacion])
VALUES (1, CAST(1 AS bit), 80.0, 55.0, N'Exhibición principal', 29.0, 22.0, N'Tienda'),
(2, CAST(1 AS bit), 80.0, 55.0, N'Cuarentena', 29.0, 22.0, N'Bodega'),
(3, CAST(1 AS bit), 80.0, 55.0, N'Plantado 120 L', 29.0, 22.0, N'Tienda'),
(4, CAST(1 AS bit), 80.0, 55.0, N'Cría de camarones', 29.0, 22.0, N'Invernadero 1');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'HumedadMax', N'HumedadMin', N'Nombre', N'TemperaturaMax', N'TemperaturaMin', N'Ubicacion') AND [object_id] = OBJECT_ID(N'[ia].[Acuario]'))
    SET IDENTITY_INSERT [ia].[Acuario] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Nombre') AND [object_id] = OBJECT_ID(N'[inv].[Categoria]'))
    SET IDENTITY_INSERT [inv].[Categoria] ON;
INSERT INTO [inv].[Categoria] ([Id], [Activa], [Nombre])
VALUES (1, CAST(1 AS bit), N'Plantas'),
(2, CAST(1 AS bit), N'Peces'),
(3, CAST(1 AS bit), N'Invertebrados'),
(4, CAST(1 AS bit), N'Alimentos'),
(5, CAST(1 AS bit), N'Aditivos'),
(6, CAST(1 AS bit), N'Filtración'),
(7, CAST(1 AS bit), N'Iluminación'),
(8, CAST(1 AS bit), N'Hardscape'),
(9, CAST(1 AS bit), N'Smart'),
(10, CAST(1 AS bit), N'Otros');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Nombre') AND [object_id] = OBJECT_ID(N'[inv].[Categoria]'))
    SET IDENTITY_INSERT [inv].[Categoria] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'LimiteCredito', N'ListaPreciosId', N'Nombre', N'Telefono', N'Tipo') AND [object_id] = OBJECT_ID(N'[cli].[Cliente]'))
    SET IDENTITY_INSERT [cli].[Cliente] ON;
INSERT INTO [cli].[Cliente] ([Id], [Activo], [Correo], [Identificacion], [LimiteCredito], [ListaPreciosId], [Nombre], [Telefono], [Tipo])
VALUES (1, CAST(1 AS bit), N'maria.f@correo.demo', N'1-1234-0567', 0.0, NULL, N'María Fernández', N'8812-3344', N'Detalle'),
(4, CAST(1 AS bit), N'jose.r@correo.demo', N'2-0456-0789', 0.0, NULL, N'José Ramírez', N'8701-5566', N'Detalle'),
(5, CAST(1 AS bit), N'sofia.a@correo.demo', N'1-0987-0654', 0.0, NULL, N'Sofía Alvarado', N'8899-0011', N'Detalle'),
(7, CAST(0 AS bit), N'r.ugalde@correo.demo', N'1-1111-2222', 0.0, NULL, N'Ricardo Ugalde', N'8600-7788', N'Detalle');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'LimiteCredito', N'ListaPreciosId', N'Nombre', N'Telefono', N'Tipo') AND [object_id] = OBJECT_ID(N'[cli].[Cliente]'))
    SET IDENTITY_INSERT [cli].[Cliente] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Estado', N'Fecha', N'IdOrigen', N'Mensaje', N'Plataforma', N'SincronizacionId') AND [object_id] = OBJECT_ID(N'[intg].[ErrorSincronizacion]'))
    SET IDENTITY_INSERT [intg].[ErrorSincronizacion] ON;
INSERT INTO [intg].[ErrorSincronizacion] ([Id], [Entidad], [Estado], [Fecha], [IdOrigen], [Mensaje], [Plataforma], [SincronizacionId])
VALUES (39, N'Producto', N'Resuelto', '2026-11-29T12:00:00.0000000', N'SKU PLA-099', N'Producto sin equivalente en el catálogo del BackOffice', N'Mi Pyme Store', NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Estado', N'Fecha', N'IdOrigen', N'Mensaje', N'Plataforma', N'SincronizacionId') AND [object_id] = OBJECT_ID(N'[intg].[ErrorSincronizacion]'))
    SET IDENTITY_INSERT [intg].[ErrorSincronizacion] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Nombre', N'Tipo') AND [object_id] = OBJECT_ID(N'[pro].[EspacioProduccion]'))
    SET IDENTITY_INSERT [pro].[EspacioProduccion] ON;
INSERT INTO [pro].[EspacioProduccion] ([Id], [Activo], [Nombre], [Tipo])
VALUES (1, CAST(1 AS bit), N'Invernadero 1 · Mesa 1', N'Mesa de cultivo'),
(2, CAST(1 AS bit), N'Invernadero 1 · Mesa 2', N'Mesa de cultivo'),
(3, CAST(1 AS bit), N'Sala de propagación', N'Propagación'),
(4, CAST(1 AS bit), N'Pecera de cultivo emergido', N'Pecera'),
(5, CAST(0 AS bit), N'Invernadero 2 · Mesa 1', N'Mesa de cultivo');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Nombre', N'Tipo') AND [object_id] = OBJECT_ID(N'[pro].[EspacioProduccion]'))
    SET IDENTITY_INSERT [pro].[EspacioProduccion] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'DiasEstimados', N'NombreCientifico', N'NombreComun') AND [object_id] = OBJECT_ID(N'[pro].[Especie]'))
    SET IDENTITY_INSERT [pro].[Especie] ON;
INSERT INTO [pro].[Especie] ([Id], [Activa], [DiasEstimados], [NombreCientifico], [NombreComun])
VALUES (1, CAST(1 AS bit), 120, N'Anubias barteri', N'Anubias'),
(2, CAST(1 AS bit), 45, N'Bacopa caroliniana', N'Bacopa'),
(3, CAST(1 AS bit), 60, N'Hydrocotyle tripartita', N'Hydrocotyle'),
(4, CAST(1 AS bit), 50, N'Alternanthera reineckii', N'Alternanthera'),
(5, CAST(0 AS bit), 40, N'Hottonia palustris', N'Hottonia');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'DiasEstimados', N'NombreCientifico', N'NombreComun') AND [object_id] = OBJECT_ID(N'[pro].[Especie]'))
    SET IDENTITY_INSERT [pro].[Especie] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] ON;
INSERT INTO [fac].[Factura] ([Id], [ClienteId], [Condicion], [Consecutivo], [EstadoHacienda], [Fecha], [Saldo], [Total], [Vencimiento], [VentaId])
VALUES (9, NULL, N'Contado', N'00100001010000000219', N'Rechazada', '2026-10-26T12:00:00.0000000', 12000.0, 12000.0, NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Codigo', N'Estado', N'IntervaloMinutos', N'Nombre', N'ProximaEjecucion', N'UltimoResultado', N'Version') AND [object_id] = OBJECT_ID(N'[ia].[FuncionAgente]'))
    SET IDENTITY_INSERT [ia].[FuncionAgente] ON;
INSERT INTO [ia].[FuncionAgente] ([Id], [Codigo], [Estado], [IntervaloMinutos], [Nombre], [ProximaEjecucion], [UltimoResultado], [Version])
VALUES (1, N'LECTURAS', N'Validada', 15, N'Centralizar lecturas de temperatura y humedad (MOES)', '2026-12-01T12:11:00.0000000', N'Exitosa', 3),
(2, N'DISPOSITIVOS', N'Validada', 30, N'Revisar conexión y errores de dispositivos', '2026-12-01T12:24:00.0000000', N'Con advertencias', 2),
(3, N'CONSOLIDAR', N'Validada', 60, N'Consolidar información por acuario', '2026-12-01T12:41:00.0000000', N'Exitosa', 1),
(4, N'TENDENCIAS', N'No validada', 360, N'Identificar tendencias ambientales', NULL, N'Pendiente', 1),
(5, N'ILUMINACION', N'Validada', 15, N'Centralizar estados de iluminación', '2026-12-01T12:09:00.0000000', N'Exitosa', 2);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Codigo', N'Estado', N'IntervaloMinutos', N'Nombre', N'ProximaEjecucion', N'UltimoResultado', N'Version') AND [object_id] = OBJECT_ID(N'[ia].[FuncionAgente]'))
    SET IDENTITY_INSERT [ia].[FuncionAgente] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descuento', N'Nombre') AND [object_id] = OBJECT_ID(N'[cli].[ListaPrecios]'))
    SET IDENTITY_INSERT [cli].[ListaPrecios] ON;
INSERT INTO [cli].[ListaPrecios] ([Id], [Descuento], [Nombre])
VALUES (1, 15.0, N'Mayorista A'),
(2, 10.0, N'Mayorista B');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descuento', N'Nombre') AND [object_id] = OBJECT_ID(N'[cli].[ListaPrecios]'))
    SET IDENTITY_INSERT [cli].[ListaPrecios] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[inv].[Proveedor]'))
    SET IDENTITY_INSERT [inv].[Proveedor] ON;
INSERT INTO [inv].[Proveedor] ([Id], [Activo], [Correo], [Identificacion], [Nombre], [Telefono])
VALUES (1, CAST(1 AS bit), N'ventas@pacifico.demo', N'3-101-200300', N'Acuarios del Pacífico S.A.', N'2222-1010'),
(2, CAST(1 AS bit), N'pedidos@aquatrop.demo', N'3-101-400500', N'Importadora AquaTrop', N'2290-2020'),
(3, CAST(1 AS bit), N'info@pecescr.demo', N'3-101-600700', N'Distribuidora Peces CR', N'2440-3030');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'Nombre', N'Telefono') AND [object_id] = OBJECT_ID(N'[inv].[Proveedor]'))
    SET IDENTITY_INSERT [inv].[Proveedor] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[seg].[Rol]'))
    SET IDENTITY_INSERT [seg].[Rol] ON;
INSERT INTO [seg].[Rol] ([Id], [Descripcion], [Nombre])
VALUES (1, N'Gestiona catálogos, usuarios, roles y permisos, el agente de IA, las integraciones y los reportes.', N'Administrador'),
(2, N'Registra producción, inventario, ventas, pedidos y clientes, y consulta entregas.', N'Colaborador'),
(3, N'Registra ventas, pedidos y reservas, atiende clientes y consulta existencias.', N'Vendedor'),
(4, N'Consulta las entregas asignadas y actualiza su estado.', N'Repartidor'),
(5, N'Consulta los movimientos de un producto.', N'Encargado de inventario'),
(6, N'Genera y consulta facturas electrónicas y registra pagos.', N'Usuario de facturación'),
(7, N'Consulta cuentas por cobrar y liquida comisiones.', N'Usuario financiero');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Descripcion', N'Nombre') AND [object_id] = OBJECT_ID(N'[seg].[Rol]'))
    SET IDENTITY_INSERT [seg].[Rol] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Errores', N'Fecha', N'Plataforma', N'Procesados', N'Resultado', N'Tipo') AND [object_id] = OBJECT_ID(N'[intg].[Sincronizacion]'))
    SET IDENTITY_INSERT [intg].[Sincronizacion] ON;
INSERT INTO [intg].[Sincronizacion] ([Id], [Entidad], [Errores], [Fecha], [Plataforma], [Procesados], [Resultado], [Tipo])
VALUES (297, N'Existencias', 1, '2026-12-01T06:00:00.0000000', N'Odoo', 0, N'Fallida', N'Automática'),
(298, N'Pedidos', 0, '2026-12-01T10:00:00.0000000', N'Odoo', 3, N'Exitosa', N'Manual'),
(299, N'Existencias', 0, '2026-12-01T10:45:00.0000000', N'Mi Pyme Store', 38, N'Exitosa', N'Automática'),
(300, N'Clientes mayoristas', 1, '2026-12-01T11:40:00.0000000', N'Odoo', 12, N'Con advertencias', N'Automática'),
(301, N'Ventas', 0, '2026-12-01T11:45:00.0000000', N'Mi Pyme Store', 4, N'Exitosa', N'Automática');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Errores', N'Fecha', N'Plataforma', N'Procesados', N'Resultado', N'Tipo') AND [object_id] = OBJECT_ID(N'[intg].[Sincronizacion]'))
    SET IDENTITY_INSERT [intg].[Sincronizacion] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Nombre', N'Tipo') AND [object_id] = OBJECT_ID(N'[inv].[Ubicacion]'))
    SET IDENTITY_INSERT [inv].[Ubicacion] ON;
INSERT INTO [inv].[Ubicacion] ([Id], [Activa], [Nombre], [Tipo])
VALUES (1, CAST(1 AS bit), N'Estanque A1', N'Estanque'),
(2, CAST(1 AS bit), N'Estanque A2', N'Estanque'),
(3, CAST(1 AS bit), N'Estanque B1', N'Estanque'),
(4, CAST(1 AS bit), N'Estanque B2', N'Estanque'),
(5, CAST(1 AS bit), N'Área de venta', N'Tienda'),
(6, CAST(1 AS bit), N'Bodega', N'Bodega');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activa', N'Nombre', N'Tipo') AND [object_id] = OBJECT_ID(N'[inv].[Ubicacion]'))
    SET IDENTITY_INSERT [inv].[Ubicacion] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'LimiteCredito', N'ListaPreciosId', N'Nombre', N'Telefono', N'Tipo') AND [object_id] = OBJECT_ID(N'[cli].[Cliente]'))
    SET IDENTITY_INSERT [cli].[Cliente] ON;
INSERT INTO [cli].[Cliente] ([Id], [Activo], [Correo], [Identificacion], [LimiteCredito], [ListaPreciosId], [Nombre], [Telefono], [Tipo])
VALUES (2, CAST(1 AS bit), N'compras@arrecife.demo', N'3-101-456789', 500000.0, 1, N'Acuario El Arrecife S.A.', N'2255-6677', N'Mayorista'),
(3, CAST(1 AS bit), N'pedidos@mascotas.demo', N'3-101-998877', 300000.0, 2, N'Mascotas Felices Ltda.', N'2440-1122', N'Mayorista'),
(6, CAST(1 AS bit), N'info@petsc.demo', N'3-101-112233', 250000.0, 2, N'Pet Shop San Carlos', N'2460-3344', N'Mayorista');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Correo', N'Identificacion', N'LimiteCredito', N'ListaPreciosId', N'Nombre', N'Telefono', N'Tipo') AND [object_id] = OBJECT_ID(N'[cli].[Cliente]'))
    SET IDENTITY_INSERT [cli].[Cliente] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CantidadPlantada', N'Codigo', N'Cosechadas', N'EspacioId', N'EspecieId', N'Estado', N'Etapa', N'FechaInicio', N'Ingresadas', N'Perdidas', N'TipoProduccion') AND [object_id] = OBJECT_ID(N'[pro].[Cultivo]'))
    SET IDENTITY_INSERT [pro].[Cultivo] ON;
INSERT INTO [pro].[Cultivo] ([Id], [CantidadPlantada], [Codigo], [Cosechadas], [EspacioId], [EspecieId], [Estado], [Etapa], [FechaInicio], [Ingresadas], [Perdidas], [TipoProduccion])
VALUES (1, 80, N'CUL-2026-031', 50, 1, 1, N'En proceso', N'Listo para venta', '2026-07-04', 50, 6, N'Continua'),
(2, 60, N'CUL-2026-034', 0, 2, 2, N'En proceso', N'Crecimiento', '2026-10-07', 0, 4, N'Única'),
(3, 40, N'CUL-2026-036', 15, 4, 4, N'En proceso', N'Listo para venta', '2026-10-02', 15, 7, N'Continua'),
(4, 50, N'CUL-2026-038', 0, 3, 3, N'En proceso', N'Enraizamiento', '2026-11-11', 0, 2, N'Única'),
(5, 30, N'CUL-2026-039', 0, 2, 4, N'En proceso', N'Plantado', '2026-11-27', 0, 0, N'Única'),
(6, 45, N'CUL-2026-025', 40, 1, 2, N'Finalizado', N'Listo para venta', '2026-08-03', 32, 5, N'Única'),
(7, 25, N'CUL-2026-028', 0, 3, 5, N'Cancelado', N'Enraizamiento', '2026-09-02', 0, 25, N'Única');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CantidadPlantada', N'Codigo', N'Cosechadas', N'EspacioId', N'EspecieId', N'Estado', N'Etapa', N'FechaInicio', N'Ingresadas', N'Perdidas', N'TipoProduccion') AND [object_id] = OBJECT_ID(N'[pro].[Cultivo]'))
    SET IDENTITY_INSERT [pro].[Cultivo] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AcuarioId', N'Conectado', N'Error', N'EstadoLuz', N'Nombre', N'Tipo', N'UltimoReporte') AND [object_id] = OBJECT_ID(N'[ia].[Dispositivo]'))
    SET IDENTITY_INSERT [ia].[Dispositivo] ON;
INSERT INTO [ia].[Dispositivo] ([Id], [AcuarioId], [Conectado], [Error], [EstadoLuz], [Nombre], [Tipo], [UltimoReporte])
VALUES (1, 1, CAST(1 AS bit), NULL, NULL, N'Sensor MOES T-01', N'Sensor MOES', '2026-12-01T11:56:00.0000000'),
(2, 1, CAST(1 AS bit), NULL, N'Encendida', N'Luminaria LED principal', N'Luminaria', '2026-12-01T11:56:00.0000000'),
(3, 2, CAST(1 AS bit), NULL, NULL, N'Sensor MOES T-02', N'Sensor MOES', '2026-12-01T11:54:00.0000000'),
(4, 2, CAST(1 AS bit), NULL, N'Apagada', N'Luminaria cuarentena', N'Luminaria', '2026-12-01T11:54:00.0000000'),
(5, 3, CAST(1 AS bit), NULL, NULL, N'Sensor MOES T-03', N'Sensor MOES', '2026-12-01T11:57:00.0000000'),
(6, 3, CAST(1 AS bit), NULL, N'Encendida', N'Luminaria plantado', N'Luminaria', '2026-12-01T11:57:00.0000000'),
(7, 4, CAST(0 AS bit), N'Sin respuesta de la aplicación del dispositivo', NULL, N'Sensor MOES T-04', N'Sensor MOES', '2026-12-01T09:00:00.0000000'),
(8, 4, CAST(1 AS bit), NULL, N'Encendida', N'Luminaria cría', N'Luminaria', '2026-12-01T11:52:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AcuarioId', N'Conectado', N'Error', N'EstadoLuz', N'Nombre', N'Tipo', N'UltimoReporte') AND [object_id] = OBJECT_ID(N'[ia].[Dispositivo]'))
    SET IDENTITY_INSERT [ia].[Dispositivo] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Estado', N'Fecha', N'IdOrigen', N'Mensaje', N'Plataforma', N'SincronizacionId') AND [object_id] = OBJECT_ID(N'[intg].[ErrorSincronizacion]'))
    SET IDENTITY_INSERT [intg].[ErrorSincronizacion] ON;
INSERT INTO [intg].[ErrorSincronizacion] ([Id], [Entidad], [Estado], [Fecha], [IdOrigen], [Mensaje], [Plataforma], [SincronizacionId])
VALUES (40, N'Existencias', N'Sin resolver', '2026-12-01T06:00:00.0000000', N'-', N'Tiempo de espera agotado al conectar con el servicio externo', N'Odoo', 297),
(41, N'Cliente', N'Sin resolver', '2026-12-01T11:40:00.0000000', N'res.partner/882', N'La cédula jurídica ya existe en el BackOffice con otro nombre', N'Odoo', 300);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Entidad', N'Estado', N'Fecha', N'IdOrigen', N'Mensaje', N'Plataforma', N'SincronizacionId') AND [object_id] = OBJECT_ID(N'[intg].[ErrorSincronizacion]'))
    SET IDENTITY_INSERT [intg].[ErrorSincronizacion] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AcuarioId', N'Fecha', N'Humedad', N'Temperatura') AND [object_id] = OBJECT_ID(N'[ia].[LecturaAmbiental]'))
    SET IDENTITY_INSERT [ia].[LecturaAmbiental] ON;
INSERT INTO [ia].[LecturaAmbiental] ([Id], [AcuarioId], [Fecha], [Humedad], [Temperatura])
VALUES (CAST(1 AS bigint), 1, '2026-11-30T12:30:00.0000000', 63.0, 26.2),
(CAST(2 AS bigint), 1, '2026-11-30T13:00:00.0000000', 62.8, 26.2),
(CAST(3 AS bigint), 1, '2026-11-30T13:30:00.0000000', 62.3, 26.2),
(CAST(4 AS bigint), 1, '2026-11-30T14:00:00.0000000', 62.2, 26.7),
(CAST(5 AS bigint), 1, '2026-11-30T14:30:00.0000000', 62.7, 26.3),
(CAST(6 AS bigint), 1, '2026-11-30T15:00:00.0000000', 61.5, 26.4),
(CAST(7 AS bigint), 1, '2026-11-30T15:30:00.0000000', 61.6, 26.6),
(CAST(8 AS bigint), 1, '2026-11-30T16:00:00.0000000', 61.7, 26.5),
(CAST(9 AS bigint), 1, '2026-11-30T16:30:00.0000000', 61.3, 26.6),
(CAST(10 AS bigint), 1, '2026-11-30T17:00:00.0000000', 63.0, 26.6),
(CAST(11 AS bigint), 1, '2026-11-30T17:30:00.0000000', 62.1, 26.3),
(CAST(12 AS bigint), 1, '2026-11-30T18:00:00.0000000', 64.2, 25.9),
(CAST(13 AS bigint), 1, '2026-11-30T18:30:00.0000000', 63.8, 26.3),
(CAST(14 AS bigint), 1, '2026-11-30T19:00:00.0000000', 65.4, 25.5),
(CAST(15 AS bigint), 1, '2026-11-30T19:30:00.0000000', 65.8, 25.6),
(CAST(16 AS bigint), 1, '2026-11-30T20:00:00.0000000', 66.5, 25.5),
(CAST(17 AS bigint), 1, '2026-11-30T20:30:00.0000000', 65.5, 25.2),
(CAST(18 AS bigint), 1, '2026-11-30T21:00:00.0000000', 68.2, 24.9),
(CAST(19 AS bigint), 1, '2026-11-30T21:30:00.0000000', 67.0, 25.2),
(CAST(20 AS bigint), 1, '2026-11-30T22:00:00.0000000', 70.2, 24.6),
(CAST(21 AS bigint), 1, '2026-11-30T22:30:00.0000000', 69.3, 24.7),
(CAST(22 AS bigint), 1, '2026-11-30T23:00:00.0000000', 70.1, 24.0),
(CAST(23 AS bigint), 1, '2026-11-30T23:30:00.0000000', 71.6, 23.9),
(CAST(24 AS bigint), 1, '2026-12-01T00:00:00.0000000', 71.5, 23.9),
(CAST(25 AS bigint), 1, '2026-12-01T00:30:00.0000000', 72.8, 23.7),
(CAST(26 AS bigint), 1, '2026-12-01T01:00:00.0000000', 73.5, 23.5),
(CAST(27 AS bigint), 1, '2026-12-01T01:30:00.0000000', 72.3, 23.4),
(CAST(28 AS bigint), 1, '2026-12-01T02:00:00.0000000', 73.8, 23.5),
(CAST(29 AS bigint), 1, '2026-12-01T02:30:00.0000000', 73.6, 23.2),
(CAST(30 AS bigint), 1, '2026-12-01T03:00:00.0000000', 74.3, 23.5),
(CAST(31 AS bigint), 1, '2026-12-01T03:30:00.0000000', 73.0, 23.2),
(CAST(32 AS bigint), 1, '2026-12-01T04:00:00.0000000', 73.3, 23.4),
(CAST(33 AS bigint), 1, '2026-12-01T04:30:00.0000000', 74.2, 23.2),
(CAST(34 AS bigint), 1, '2026-12-01T05:00:00.0000000', 73.1, 23.4),
(CAST(35 AS bigint), 1, '2026-12-01T05:30:00.0000000', 73.8, 23.3),
(CAST(36 AS bigint), 1, '2026-12-01T06:00:00.0000000', 72.3, 23.8),
(CAST(37 AS bigint), 1, '2026-12-01T06:30:00.0000000', 71.3, 23.9),
(CAST(38 AS bigint), 1, '2026-12-01T07:00:00.0000000', 70.0, 24.4),
(CAST(39 AS bigint), 1, '2026-12-01T07:30:00.0000000', 70.1, 23.9),
(CAST(40 AS bigint), 1, '2026-12-01T08:00:00.0000000', 68.6, 24.7),
(CAST(41 AS bigint), 1, '2026-12-01T08:30:00.0000000', 70.4, 24.8),
(CAST(42 AS bigint), 1, '2026-12-01T09:00:00.0000000', 67.8, 25.0);
INSERT INTO [ia].[LecturaAmbiental] ([Id], [AcuarioId], [Fecha], [Humedad], [Temperatura])
VALUES (CAST(43 AS bigint), 1, '2026-12-01T09:30:00.0000000', 67.1, 25.1),
(CAST(44 AS bigint), 1, '2026-12-01T10:00:00.0000000', 65.7, 25.3),
(CAST(45 AS bigint), 1, '2026-12-01T10:30:00.0000000', 67.0, 25.4),
(CAST(46 AS bigint), 1, '2026-12-01T11:00:00.0000000', 64.8, 25.8),
(CAST(47 AS bigint), 1, '2026-12-01T11:30:00.0000000', 65.8, 25.7),
(CAST(48 AS bigint), 1, '2026-12-01T12:00:00.0000000', 64.2, 26.2),
(CAST(49 AS bigint), 2, '2026-11-30T12:30:00.0000000', 64.5, 25.8),
(CAST(50 AS bigint), 2, '2026-11-30T13:00:00.0000000', 62.5, 26.7),
(CAST(51 AS bigint), 2, '2026-11-30T13:30:00.0000000', 62.1, 26.5),
(CAST(52 AS bigint), 2, '2026-11-30T14:00:00.0000000', 62.1, 26.3),
(CAST(53 AS bigint), 2, '2026-11-30T14:30:00.0000000', 62.8, 26.4),
(CAST(54 AS bigint), 2, '2026-11-30T15:00:00.0000000', 61.3, 26.4),
(CAST(55 AS bigint), 2, '2026-11-30T15:30:00.0000000', 62.2, 26.4),
(CAST(56 AS bigint), 2, '2026-11-30T16:00:00.0000000', 63.2, 26.6),
(CAST(57 AS bigint), 2, '2026-11-30T16:30:00.0000000', 62.5, 26.7),
(CAST(58 AS bigint), 2, '2026-11-30T17:00:00.0000000', 62.4, 26.5),
(CAST(59 AS bigint), 2, '2026-11-30T17:30:00.0000000', 63.8, 26.4),
(CAST(60 AS bigint), 2, '2026-11-30T18:00:00.0000000', 62.8, 26.2),
(CAST(61 AS bigint), 2, '2026-11-30T18:30:00.0000000', 64.6, 26.0),
(CAST(62 AS bigint), 2, '2026-11-30T19:00:00.0000000', 64.4, 25.5),
(CAST(63 AS bigint), 2, '2026-11-30T19:30:00.0000000', 64.1, 25.7),
(CAST(64 AS bigint), 2, '2026-11-30T20:00:00.0000000', 66.6, 25.2),
(CAST(65 AS bigint), 2, '2026-11-30T20:30:00.0000000', 65.6, 25.4),
(CAST(66 AS bigint), 2, '2026-11-30T21:00:00.0000000', 67.2, 25.3),
(CAST(67 AS bigint), 2, '2026-11-30T21:30:00.0000000', 67.6, 24.8),
(CAST(68 AS bigint), 2, '2026-11-30T22:00:00.0000000', 70.1, 24.5),
(CAST(69 AS bigint), 2, '2026-11-30T22:30:00.0000000', 68.6, 24.8),
(CAST(70 AS bigint), 2, '2026-11-30T23:00:00.0000000', 71.7, 23.9),
(CAST(71 AS bigint), 2, '2026-11-30T23:30:00.0000000', 70.5, 24.4),
(CAST(72 AS bigint), 2, '2026-12-01T00:00:00.0000000', 72.9, 24.1),
(CAST(73 AS bigint), 2, '2026-12-01T00:30:00.0000000', 72.3, 23.7),
(CAST(74 AS bigint), 2, '2026-12-01T01:00:00.0000000', 73.4, 23.7),
(CAST(75 AS bigint), 2, '2026-12-01T01:30:00.0000000', 72.8, 23.4),
(CAST(76 AS bigint), 2, '2026-12-01T02:00:00.0000000', 72.9, 23.3),
(CAST(77 AS bigint), 2, '2026-12-01T02:30:00.0000000', 74.7, 23.3),
(CAST(78 AS bigint), 2, '2026-12-01T03:00:00.0000000', 74.6, 23.7),
(CAST(79 AS bigint), 2, '2026-12-01T03:30:00.0000000', 74.8, 23.2),
(CAST(80 AS bigint), 2, '2026-12-01T04:00:00.0000000', 73.4, 23.3),
(CAST(81 AS bigint), 2, '2026-12-01T04:30:00.0000000', 73.9, 23.5),
(CAST(82 AS bigint), 2, '2026-12-01T05:00:00.0000000', 72.4, 23.7),
(CAST(83 AS bigint), 2, '2026-12-01T05:30:00.0000000', 73.0, 23.7),
(CAST(84 AS bigint), 2, '2026-12-01T06:00:00.0000000', 72.1, 24.1);
INSERT INTO [ia].[LecturaAmbiental] ([Id], [AcuarioId], [Fecha], [Humedad], [Temperatura])
VALUES (CAST(85 AS bigint), 2, '2026-12-01T06:30:00.0000000', 73.2, 23.8),
(CAST(86 AS bigint), 2, '2026-12-01T07:00:00.0000000', 71.1, 24.2),
(CAST(87 AS bigint), 2, '2026-12-01T07:30:00.0000000', 71.6, 24.5),
(CAST(88 AS bigint), 2, '2026-12-01T08:00:00.0000000', 68.8, 24.4),
(CAST(89 AS bigint), 2, '2026-12-01T08:30:00.0000000', 68.9, 24.3),
(CAST(90 AS bigint), 2, '2026-12-01T09:00:00.0000000', 68.4, 25.3),
(CAST(91 AS bigint), 2, '2026-12-01T09:30:00.0000000', 68.2, 28.8),
(CAST(92 AS bigint), 2, '2026-12-01T10:00:00.0000000', 65.7, 29.7),
(CAST(93 AS bigint), 2, '2026-12-01T10:30:00.0000000', 67.4, 30.4),
(CAST(94 AS bigint), 2, '2026-12-01T11:00:00.0000000', 64.3, 31.1),
(CAST(95 AS bigint), 2, '2026-12-01T11:30:00.0000000', 65.1, 31.2),
(CAST(96 AS bigint), 2, '2026-12-01T12:00:00.0000000', 64.6, 32.1),
(CAST(97 AS bigint), 3, '2026-11-30T12:30:00.0000000', 64.3, 26.3),
(CAST(98 AS bigint), 3, '2026-11-30T13:00:00.0000000', 62.5, 26.3),
(CAST(99 AS bigint), 3, '2026-11-30T13:30:00.0000000', 63.4, 26.4),
(CAST(100 AS bigint), 3, '2026-11-30T14:00:00.0000000', 63.0, 26.4),
(CAST(101 AS bigint), 3, '2026-11-30T14:30:00.0000000', 61.6, 26.6),
(CAST(102 AS bigint), 3, '2026-11-30T15:00:00.0000000', 61.5, 26.5),
(CAST(103 AS bigint), 3, '2026-11-30T15:30:00.0000000', 62.3, 26.8),
(CAST(104 AS bigint), 3, '2026-11-30T16:00:00.0000000', 62.0, 26.3),
(CAST(105 AS bigint), 3, '2026-11-30T16:30:00.0000000', 63.0, 26.7),
(CAST(106 AS bigint), 3, '2026-11-30T17:00:00.0000000', 63.7, 26.6),
(CAST(107 AS bigint), 3, '2026-11-30T17:30:00.0000000', 62.7, 26.7),
(CAST(108 AS bigint), 3, '2026-11-30T18:00:00.0000000', 64.7, 26.4),
(CAST(109 AS bigint), 3, '2026-11-30T18:30:00.0000000', 63.9, 25.9),
(CAST(110 AS bigint), 3, '2026-11-30T19:00:00.0000000', 65.3, 25.6),
(CAST(111 AS bigint), 3, '2026-11-30T19:30:00.0000000', 65.4, 25.8),
(CAST(112 AS bigint), 3, '2026-11-30T20:00:00.0000000', 67.1, 25.2),
(CAST(113 AS bigint), 3, '2026-11-30T20:30:00.0000000', 66.5, 25.3),
(CAST(114 AS bigint), 3, '2026-11-30T21:00:00.0000000', 67.4, 25.1),
(CAST(115 AS bigint), 3, '2026-11-30T21:30:00.0000000', 68.6, 25.0),
(CAST(116 AS bigint), 3, '2026-11-30T22:00:00.0000000', 69.0, 24.6),
(CAST(117 AS bigint), 3, '2026-11-30T22:30:00.0000000', 68.7, 24.8),
(CAST(118 AS bigint), 3, '2026-11-30T23:00:00.0000000', 70.4, 23.9),
(CAST(119 AS bigint), 3, '2026-11-30T23:30:00.0000000', 70.3, 24.1),
(CAST(120 AS bigint), 3, '2026-12-01T00:00:00.0000000', 71.8, 23.7),
(CAST(121 AS bigint), 3, '2026-12-01T00:30:00.0000000', 72.2, 24.1),
(CAST(122 AS bigint), 3, '2026-12-01T01:00:00.0000000', 73.1, 23.5),
(CAST(123 AS bigint), 3, '2026-12-01T01:30:00.0000000', 73.5, 23.8),
(CAST(124 AS bigint), 3, '2026-12-01T02:00:00.0000000', 73.5, 23.8),
(CAST(125 AS bigint), 3, '2026-12-01T02:30:00.0000000', 73.4, 23.7),
(CAST(126 AS bigint), 3, '2026-12-01T03:00:00.0000000', 74.9, 23.2);
INSERT INTO [ia].[LecturaAmbiental] ([Id], [AcuarioId], [Fecha], [Humedad], [Temperatura])
VALUES (CAST(127 AS bigint), 3, '2026-12-01T03:30:00.0000000', 74.2, 23.5),
(CAST(128 AS bigint), 3, '2026-12-01T04:00:00.0000000', 74.7, 23.4),
(CAST(129 AS bigint), 3, '2026-12-01T04:30:00.0000000', 73.7, 23.2),
(CAST(130 AS bigint), 3, '2026-12-01T05:00:00.0000000', 72.8, 23.8),
(CAST(131 AS bigint), 3, '2026-12-01T05:30:00.0000000', 74.0, 23.9),
(CAST(132 AS bigint), 3, '2026-12-01T06:00:00.0000000', 71.3, 24.1),
(CAST(133 AS bigint), 3, '2026-12-01T06:30:00.0000000', 72.4, 23.7),
(CAST(134 AS bigint), 3, '2026-12-01T07:00:00.0000000', 71.8, 23.9),
(CAST(135 AS bigint), 3, '2026-12-01T07:30:00.0000000', 71.4, 24.1),
(CAST(136 AS bigint), 3, '2026-12-01T08:00:00.0000000', 70.5, 24.7),
(CAST(137 AS bigint), 3, '2026-12-01T08:30:00.0000000', 70.4, 24.5),
(CAST(138 AS bigint), 3, '2026-12-01T09:00:00.0000000', 67.1, 25.2),
(CAST(139 AS bigint), 3, '2026-12-01T09:30:00.0000000', 68.3, 24.9),
(CAST(140 AS bigint), 3, '2026-12-01T10:00:00.0000000', 66.8, 25.1),
(CAST(141 AS bigint), 3, '2026-12-01T10:30:00.0000000', 66.2, 25.4),
(CAST(142 AS bigint), 3, '2026-12-01T11:00:00.0000000', 64.4, 25.7),
(CAST(143 AS bigint), 3, '2026-12-01T11:30:00.0000000', 65.3, 25.9),
(CAST(144 AS bigint), 3, '2026-12-01T12:00:00.0000000', 63.4, 26.2),
(CAST(145 AS bigint), 4, '2026-11-30T12:30:00.0000000', 63.0, 26.2),
(CAST(146 AS bigint), 4, '2026-11-30T13:00:00.0000000', 63.5, 26.2),
(CAST(147 AS bigint), 4, '2026-11-30T13:30:00.0000000', 63.8, 26.3),
(CAST(148 AS bigint), 4, '2026-11-30T14:00:00.0000000', 61.2, 26.5),
(CAST(149 AS bigint), 4, '2026-11-30T14:30:00.0000000', 61.9, 26.6),
(CAST(150 AS bigint), 4, '2026-11-30T15:00:00.0000000', 61.4, 26.4),
(CAST(151 AS bigint), 4, '2026-11-30T15:30:00.0000000', 61.2, 26.7),
(CAST(152 AS bigint), 4, '2026-11-30T16:00:00.0000000', 61.6, 26.8),
(CAST(153 AS bigint), 4, '2026-11-30T16:30:00.0000000', 61.6, 26.6),
(CAST(154 AS bigint), 4, '2026-11-30T17:00:00.0000000', 63.1, 26.5),
(CAST(155 AS bigint), 4, '2026-11-30T17:30:00.0000000', 62.5, 26.6),
(CAST(156 AS bigint), 4, '2026-11-30T18:00:00.0000000', 63.6, 26.2),
(CAST(157 AS bigint), 4, '2026-11-30T18:30:00.0000000', 63.1, 26.1),
(CAST(158 AS bigint), 4, '2026-11-30T19:00:00.0000000', 65.1, 26.0),
(CAST(159 AS bigint), 4, '2026-11-30T19:30:00.0000000', 65.3, 25.8),
(CAST(160 AS bigint), 4, '2026-11-30T20:00:00.0000000', 66.8, 25.4),
(CAST(161 AS bigint), 4, '2026-11-30T20:30:00.0000000', 66.8, 25.7),
(CAST(162 AS bigint), 4, '2026-11-30T21:00:00.0000000', 67.6, 24.8),
(CAST(163 AS bigint), 4, '2026-11-30T21:30:00.0000000', 68.6, 25.0),
(CAST(164 AS bigint), 4, '2026-11-30T22:00:00.0000000', 69.2, 24.7),
(CAST(165 AS bigint), 4, '2026-11-30T22:30:00.0000000', 70.1, 24.6),
(CAST(166 AS bigint), 4, '2026-11-30T23:00:00.0000000', 72.0, 24.2),
(CAST(167 AS bigint), 4, '2026-11-30T23:30:00.0000000', 71.7, 24.2),
(CAST(168 AS bigint), 4, '2026-12-01T00:00:00.0000000', 72.1, 23.6);
INSERT INTO [ia].[LecturaAmbiental] ([Id], [AcuarioId], [Fecha], [Humedad], [Temperatura])
VALUES (CAST(169 AS bigint), 4, '2026-12-01T00:30:00.0000000', 71.6, 23.8),
(CAST(170 AS bigint), 4, '2026-12-01T01:00:00.0000000', 73.0, 23.7),
(CAST(171 AS bigint), 4, '2026-12-01T01:30:00.0000000', 74.1, 23.3),
(CAST(172 AS bigint), 4, '2026-12-01T02:00:00.0000000', 73.4, 23.4),
(CAST(173 AS bigint), 4, '2026-12-01T02:30:00.0000000', 74.2, 23.4),
(CAST(174 AS bigint), 4, '2026-12-01T03:00:00.0000000', 73.2, 23.3),
(CAST(175 AS bigint), 4, '2026-12-01T03:30:00.0000000', 74.6, 23.2),
(CAST(176 AS bigint), 4, '2026-12-01T04:00:00.0000000', 74.6, 23.4),
(CAST(177 AS bigint), 4, '2026-12-01T04:30:00.0000000', 73.8, 23.7),
(CAST(178 AS bigint), 4, '2026-12-01T05:00:00.0000000', 74.1, 23.4),
(CAST(179 AS bigint), 4, '2026-12-01T05:30:00.0000000', 73.5, 23.8),
(CAST(180 AS bigint), 4, '2026-12-01T06:00:00.0000000', 72.9, 24.0),
(CAST(181 AS bigint), 4, '2026-12-01T06:30:00.0000000', 71.9, 23.9),
(CAST(182 AS bigint), 4, '2026-12-01T07:00:00.0000000', 70.2, 23.9),
(CAST(183 AS bigint), 4, '2026-12-01T07:30:00.0000000', 71.3, 24.4),
(CAST(184 AS bigint), 4, '2026-12-01T08:00:00.0000000', 69.7, 24.8),
(CAST(185 AS bigint), 4, '2026-12-01T08:30:00.0000000', 69.3, 24.4),
(CAST(186 AS bigint), 4, '2026-12-01T09:00:00.0000000', 67.7, 24.8);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AcuarioId', N'Fecha', N'Humedad', N'Temperatura') AND [object_id] = OBJECT_ID(N'[ia].[LecturaAmbiental]'))
    SET IDENTITY_INSERT [ia].[LecturaAmbiental] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Estado', N'Fecha', N'Impuestos', N'Numero', N'ProveedorId', N'Subtotal', N'Total', N'Transporte') AND [object_id] = OBJECT_ID(N'[inv].[OrdenCompra]'))
    SET IDENTITY_INSERT [inv].[OrdenCompra] ON;
INSERT INTO [inv].[OrdenCompra] ([Id], [Estado], [Fecha], [Impuestos], [Numero], [ProveedorId], [Subtotal], [Total], [Transporte])
VALUES (1, N'Recibida', '2026-11-17', 20800.0, N'OC-0045', 1, 160000.0, 185400.0, 4600.0),
(2, N'Parcial', '2026-11-25', 46800.0, N'OC-0046', 2, 360000.0, 412750.0, 5950.0),
(3, N'Enviada', '2026-11-29', 10920.0, N'OC-0047', 3, 84000.0, 96300.0, 1380.0),
(4, N'Cancelada', '2026-11-30', 6500.0, N'OC-0048', 2, 50000.0, 58000.0, 1500.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Estado', N'Fecha', N'Impuestos', N'Numero', N'ProveedorId', N'Subtotal', N'Total', N'Transporte') AND [object_id] = OBJECT_ID(N'[inv].[OrdenCompra]'))
    SET IDENTITY_INSERT [inv].[OrdenCompra] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Estado', N'Fecha', N'FechaAcordada', N'Numero', N'Origen', N'TipoEntrega', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[Pedido]'))
    SET IDENTITY_INSERT [ven].[Pedido] ON;
INSERT INTO [ven].[Pedido] ([Id], [ClienteId], [Estado], [Fecha], [FechaAcordada], [Numero], [Origen], [TipoEntrega], [Total])
VALUES (115, 1, N'Cancelado', '2026-11-27T12:00:00.0000000', '2026-11-28', N'P-000115', N'Teléfono', N'Retiro', 4000.0),
(118, 4, N'Listo para retiro', '2026-11-30T12:00:00.0000000', '2026-12-01', N'P-000118', N'Tienda física', N'Retiro', 8000.0),
(119, 5, N'En ruta', '2026-12-01T07:00:00.0000000', '2026-12-01', N'P-000119', N'Mi Pyme Store', N'Domicilio', 20500.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Estado', N'Fecha', N'FechaAcordada', N'Numero', N'Origen', N'TipoEntrega', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[Pedido]'))
    SET IDENTITY_INSERT [ven].[Pedido] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'CategoriaId', N'Codigo', N'CostoUnitario', N'ExistenciaMinima', N'Nombre', N'PrecioDetalle') AND [object_id] = OBJECT_ID(N'[inv].[Producto]'))
    SET IDENTITY_INSERT [inv].[Producto] ON;
INSERT INTO [inv].[Producto] ([Id], [Activo], [CategoriaId], [Codigo], [CostoUnitario], [ExistenciaMinima], [Nombre], [PrecioDetalle])
VALUES (1, CAST(1 AS bit), 2, N'PEZ-001', 950.0, 20, N'Pez Ancistrus', 2000.0),
(2, CAST(1 AS bit), 2, N'PEZ-002', 2300.0, 10, N'Pez Ángel Glow M', 5000.0),
(3, CAST(1 AS bit), 2, N'PEZ-003', 1600.0, 5, N'Locha cara de caballo', 3500.0),
(4, CAST(1 AS bit), 3, N'CAM-001', 1100.0, 10, N'Neocaridina azul', 2500.0),
(5, CAST(1 AS bit), 1, N'PLA-001', 1300.0, 10, N'Anubias barteri', 5000.0),
(6, CAST(1 AS bit), 1, N'PLA-002', 300.0, 10, N'Bacopa caroliniana', 1250.0),
(7, CAST(1 AS bit), 1, N'PLA-003', 800.0, 10, N'Hydrocotyle tripartita', 3000.0),
(8, CAST(1 AS bit), 1, N'PLA-004', 320.0, 10, N'Alternanthera reineckii', 1250.0),
(9, CAST(1 AS bit), 4, N'ALI-001', 3900.0, 12, N'Sera Vipachips wafers 100 ml (37 g)', 6250.0),
(10, CAST(1 AS bit), 6, N'FIL-001', 310000.0, 2, N'Filtro externo canister en acero 304, 24 L', 474100.0),
(11, CAST(1 AS bit), 7, N'ILU-001', 47000.0, 2, N'Week Aqua M300PRO-K lámpara LED RGB+UV 1500 lm', 75300.0),
(12, CAST(1 AS bit), 5, N'ADI-001', 2200.0, 10, N'Aquas acondicionador de agua 100 ml', 4000.0),
(13, CAST(0 AS bit), 8, N'HAR-001', 7600.0, 5, N'Sustrato orgánico Aqua Soil 1-4 mm, 3 L', 12700.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'CategoriaId', N'Codigo', N'CostoUnitario', N'ExistenciaMinima', N'Nombre', N'PrecioDetalle') AND [object_id] = OBJECT_ID(N'[inv].[Producto]'))
    SET IDENTITY_INSERT [inv].[Producto] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueadoHasta', N'ClaveHash', N'Correo', N'FechaCreacion', N'IntentosFallidos', N'NombreCompleto', N'NombreUsuario', N'RolId', N'UltimoAcceso') AND [object_id] = OBJECT_ID(N'[seg].[Usuario]'))
    SET IDENTITY_INSERT [seg].[Usuario] ON;
INSERT INTO [seg].[Usuario] ([Id], [Activo], [BloqueadoHasta], [ClaveHash], [Correo], [FechaCreacion], [IntentosFallidos], [NombreCompleto], [NombreUsuario], [RolId], [UltimoAcceso])
VALUES (1, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'admin@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Ana Rodríguez', N'admin', 1, '2026-12-01T11:00:00.0000000'),
(2, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'colaborador@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Carlos Jiménez', N'colaborador', 2, '2026-12-01T09:00:00.0000000'),
(3, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'vendedor@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Valeria Solís', N'vendedor', 3, '2026-12-01T11:00:00.0000000'),
(4, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'repartidor@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Diego Mora', N'repartidor', 4, '2026-11-30T12:00:00.0000000'),
(5, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'inventario@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Irene Castro', N'inventario', 5, '2026-11-29T12:00:00.0000000'),
(6, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'facturacion@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Fernando Vargas', N'facturacion', 6, '2026-12-01T07:00:00.0000000'),
(7, CAST(1 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'financiero@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Laura Quesada', N'financiero', 7, '2026-11-28T12:00:00.0000000'),
(8, CAST(0 AS bit), NULL, N'PBKDF2-SHA256$100000$6D8axhcaHrHJU56NZqWirg==$GMJkGMdHP6nlCnStIRPSYW/LU0kLrcO3AVVFob+y4Qs=', N'vendedor2@cfarm.demo', '2026-09-23T00:00:00.0000000', 0, N'Mario Brenes', N'vendedor2', 3, '2026-10-22T12:00:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'BloqueadoHasta', N'ClaveHash', N'Correo', N'FechaCreacion', N'IntentosFallidos', N'NombreCompleto', N'NombreUsuario', N'RolId', N'UltimoAcceso') AND [object_id] = OBJECT_ID(N'[seg].[Usuario]'))
    SET IDENTITY_INSERT [seg].[Usuario] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Canal', N'ClienteId', N'Descuento', N'Estado', N'Fecha', N'Impuesto', N'MetodoPago', N'Numero', N'Subtotal', N'Total', N'VendedorId') AND [object_id] = OBJECT_ID(N'[ven].[Venta]'))
    SET IDENTITY_INSERT [ven].[Venta] ON;
INSERT INTO [ven].[Venta] ([Id], [Canal], [ClienteId], [Descuento], [Estado], [Fecha], [Impuesto], [MetodoPago], [Numero], [Subtotal], [Total], [VendedorId])
VALUES (233, N'Mi Pyme Store', 4, 0.0, N'Confirmada', '2026-11-26T12:00:00.0000000', 9583.19, N'Tarjeta', N'V-000233', 73716.81, 83300.0, NULL),
(237, N'Mi Pyme Store', 5, 0.0, N'Confirmada', '2026-11-30T11:00:00.0000000', 2933.63, N'Tarjeta', N'V-000237', 22566.37, 25500.0, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Canal', N'ClienteId', N'Descuento', N'Estado', N'Fecha', N'Impuesto', N'MetodoPago', N'Numero', N'Subtotal', N'Total', N'VendedorId') AND [object_id] = OBJECT_ID(N'[ven].[Venta]'))
    SET IDENTITY_INSERT [ven].[Venta] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Estado', N'Periodo', N'Porcentaje', N'VendedorId', N'VentasPagadas') AND [object_id] = OBJECT_ID(N'[fac].[Comision]'))
    SET IDENTITY_INSERT [fac].[Comision] ON;
INSERT INTO [fac].[Comision] ([Id], [Estado], [Periodo], [Porcentaje], [VendedorId], [VentasPagadas])
VALUES (1, N'Liquidada', '2026-10-01', 3.0, 3, 385900.0),
(2, N'Liquidada', '2026-10-01', 4.0, 8, 702450.0),
(3, N'Por liquidar', '2026-11-01', 3.0, 3, 412600.0),
(4, N'Por liquidar', '2026-11-01', 4.0, 8, 638200.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Estado', N'Periodo', N'Porcentaje', N'VendedorId', N'VentasPagadas') AND [object_id] = OBJECT_ID(N'[fac].[Comision]'))
    SET IDENTITY_INSERT [fac].[Comision] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Direccion', N'Estado', N'Fecha', N'Observacion', N'PedidoId', N'RepartidorId') AND [object_id] = OBJECT_ID(N'[log].[Entrega]'))
    SET IDENTITY_INSERT [log].[Entrega] ON;
INSERT INTO [log].[Entrega] ([Id], [Direccion], [Estado], [Fecha], [Observacion], [PedidoId], [RepartidorId])
VALUES (51, N'Heredia, San Francisco, 200 m norte del parque', N'En ruta', '2026-12-01', NULL, 119, 4);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Direccion', N'Estado', N'Fecha', N'Observacion', N'PedidoId', N'RepartidorId') AND [object_id] = OBJECT_ID(N'[log].[Entrega]'))
    SET IDENTITY_INSERT [log].[Entrega] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductoId', N'UbicacionId', N'CantidadFisica', N'CantidadReservada') AND [object_id] = OBJECT_ID(N'[inv].[Existencia]'))
    SET IDENTITY_INSERT [inv].[Existencia] ON;
INSERT INTO [inv].[Existencia] ([ProductoId], [UbicacionId], [CantidadFisica], [CantidadReservada])
VALUES (1, 1, 120, 20),
(2, 2, 60, 10),
(3, 3, 15, 3),
(4, 4, 8, 8),
(5, 5, 40, 5),
(6, 5, 25, 0),
(7, 5, 12, 4),
(8, 5, 4, 6),
(9, 6, 36, 0),
(10, 6, 7, 1),
(11, 6, 3, 0),
(12, 6, 22, 2);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductoId', N'UbicacionId', N'CantidadFisica', N'CantidadReservada') AND [object_id] = OBJECT_ID(N'[inv].[Existencia]'))
    SET IDENTITY_INSERT [inv].[Existencia] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] ON;
INSERT INTO [fac].[Factura] ([Id], [ClienteId], [Condicion], [Consecutivo], [EstadoHacienda], [Fecha], [Saldo], [Total], [Vencimiento], [VentaId])
VALUES (1, 4, N'Contado', N'00100001010000000233', N'Aceptada', '2026-11-26T12:05:00.0000000', 0.0, 83300.0, NULL, 233),
(4, 5, N'Contado', N'00100001010000000237', N'Aceptada', '2026-11-30T11:05:00.0000000', 0.0, 25500.0, NULL, 237),
(8, 2, N'Crédito', N'00100001010000000221', N'Aceptada', '2026-10-27T12:00:00.0000000', 29180.0, 58400.0, '2026-11-26', NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Fecha', N'ProductoId', N'Referencia', N'Tipo', N'UbicacionId', N'UsuarioId') AND [object_id] = OBJECT_ID(N'[inv].[MovimientoInventario]'))
    SET IDENTITY_INSERT [inv].[MovimientoInventario] ON;
INSERT INTO [inv].[MovimientoInventario] ([Id], [Cantidad], [Fecha], [ProductoId], [Referencia], [Tipo], [UbicacionId], [UsuarioId])
VALUES (CAST(1 AS bigint), 48, '2026-11-11T12:00:00.0000000', 9, N'REC-0039', N'Entrada por recepción', 6, 1),
(CAST(2 AS bigint), 30, '2026-11-16T12:00:00.0000000', 5, N'COS-0021', N'Ingreso de cosecha', 5, 2),
(CAST(3 AS bigint), 150, '2026-11-19T12:00:00.0000000', 1, N'REC-0041', N'Entrada por recepción', 1, 1),
(CAST(4 AS bigint), 15, '2026-11-21T12:00:00.0000000', 8, N'COS-0022', N'Ingreso de cosecha', 5, 2),
(CAST(5 AS bigint), -10, '2026-11-22T12:00:00.0000000', 1, N'TRA-0017', N'Traslado (salida)', 1, 2),
(CAST(6 AS bigint), 10, '2026-11-22T12:00:00.0000000', 1, N'TRA-0017', N'Traslado (entrada)', 1, 2),
(CAST(7 AS bigint), -12, '2026-11-23T12:00:00.0000000', 9, N'V-000228', N'Salida por venta', 6, 3),
(CAST(8 AS bigint), 20, '2026-11-24T12:00:00.0000000', 5, N'COS-0024', N'Ingreso de cosecha', 5, 2),
(CAST(9 AS bigint), -5, '2026-11-25T12:00:00.0000000', 1, N'PER-0102', N'Pérdida', 1, 2),
(CAST(10 AS bigint), -6, '2026-11-26T12:00:00.0000000', 8, N'PER-0104', N'Pérdida', 5, 2),
(CAST(11 AS bigint), -12, '2026-11-27T12:00:00.0000000', 1, N'V-000231', N'Salida por venta', 1, 3),
(CAST(12 AS bigint), -10, '2026-11-28T12:00:00.0000000', 5, N'V-000236', N'Salida por venta', 5, 3),
(CAST(13 AS bigint), -3, '2026-11-29T12:00:00.0000000', 1, N'AJU-0008', N'Ajuste por conteo', 1, 1),
(CAST(14 AS bigint), -5, '2026-11-29T12:00:00.0000000', 8, N'V-000240', N'Salida por venta', 5, 3),
(CAST(15 AS bigint), -10, '2026-11-30T12:00:00.0000000', 1, N'P-000118', N'Salida por retiro de pedido', 1, 3);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Fecha', N'ProductoId', N'Referencia', N'Tipo', N'UbicacionId', N'UsuarioId') AND [object_id] = OBJECT_ID(N'[inv].[MovimientoInventario]'))
    SET IDENTITY_INSERT [inv].[MovimientoInventario] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'CantidadRecibida', N'CostoUnitario', N'OrdenCompraId', N'ProductoId') AND [object_id] = OBJECT_ID(N'[inv].[OrdenCompraDetalle]'))
    SET IDENTITY_INSERT [inv].[OrdenCompraDetalle] ON;
INSERT INTO [inv].[OrdenCompraDetalle] ([Id], [Cantidad], [CantidadRecibida], [CostoUnitario], [OrdenCompraId], [ProductoId])
VALUES (1, 60, 60, 950.0, 1, 1),
(2, 10, 10, 3900.0, 1, 9),
(3, 20, 20, 2200.0, 1, 12),
(4, 25, 25, 800.0, 1, 7),
(5, 4, 4, 47000.0, 2, 11),
(6, 40, 40, 2300.0, 2, 2),
(7, 40, 20, 1100.0, 2, 4),
(8, 45, 0, 800.0, 2, 7),
(9, 30, 0, 1600.0, 3, 3),
(10, 45, 0, 800.0, 3, 7),
(11, 10, 0, 2200.0, 4, 12),
(12, 35, 0, 800.0, 4, 7);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'CantidadRecibida', N'CostoUnitario', N'OrdenCompraId', N'ProductoId') AND [object_id] = OBJECT_ID(N'[inv].[OrdenCompraDetalle]'))
    SET IDENTITY_INSERT [inv].[OrdenCompraDetalle] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Estado', N'Fecha', N'FechaAcordada', N'Numero', N'Origen', N'TipoEntrega', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[Pedido]'))
    SET IDENTITY_INSERT [ven].[Pedido] ON;
INSERT INTO [ven].[Pedido] ([Id], [ClienteId], [Estado], [Fecha], [FechaAcordada], [Numero], [Origen], [TipoEntrega], [Total])
VALUES (116, 3, N'Completado', '2026-11-28T12:00:00.0000000', '2026-11-29', N'P-000116', N'Odoo', N'Domicilio', 67500.0),
(117, 6, N'Pendiente', '2026-11-30T12:00:00.0000000', '2026-12-01', N'P-000117', N'Teléfono', N'Domicilio', 38250.0),
(120, 2, N'Preparación', '2026-12-01T11:00:00.0000000', '2026-12-02', N'P-000120', N'Vendedor en ruta', N'Domicilio', 59500.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Estado', N'Fecha', N'FechaAcordada', N'Numero', N'Origen', N'TipoEntrega', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[Pedido]'))
    SET IDENTITY_INSERT [ven].[Pedido] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'PedidoId', N'PrecioUnitario', N'ProductoId', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[PedidoDetalle]'))
    SET IDENTITY_INSERT [ven].[PedidoDetalle] ON;
INSERT INTO [ven].[PedidoDetalle] ([Id], [Cantidad], [PedidoId], [PrecioUnitario], [ProductoId], [Total])
VALUES (1, 1, 115, 4000.0, 12, 4000.0),
(6, 4, 118, 2000.0, 1, 8000.0),
(7, 2, 119, 6250.0, 9, 12500.0),
(8, 2, 119, 4000.0, 12, 8000.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'PedidoId', N'PrecioUnitario', N'ProductoId', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[PedidoDetalle]'))
    SET IDENTITY_INSERT [ven].[PedidoDetalle] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Canal', N'ClienteId', N'Descuento', N'Estado', N'Fecha', N'Impuesto', N'MetodoPago', N'Numero', N'Subtotal', N'Total', N'VendedorId') AND [object_id] = OBJECT_ID(N'[ven].[Venta]'))
    SET IDENTITY_INSERT [ven].[Venta] ON;
INSERT INTO [ven].[Venta] ([Id], [Canal], [ClienteId], [Descuento], [Estado], [Fecha], [Impuesto], [MetodoPago], [Numero], [Subtotal], [Total], [VendedorId])
VALUES (234, N'Odoo', 3, 16250.0, N'Confirmada', '2026-11-28T12:00:00.0000000', 16825.22, N'Transferencia', N'V-000234', 145674.78, 146250.0, 8),
(235, N'Tienda física', 1, 0.0, N'Anulada', '2026-11-29T12:00:00.0000000', 460.18, N'Efectivo', N'V-000235', 3539.82, 4000.0, 3),
(236, N'Teléfono', 6, 8400.0, N'Confirmada', '2026-11-30T09:00:00.0000000', 8697.35, N'Crédito', N'V-000236', 75302.65, 75600.0, 3),
(238, N'Tienda física', NULL, 0.0, N'Abierta', '2026-12-01T08:00:00.0000000', 402.65, N'SINPE Móvil', N'V-000238', 3097.35, 3500.0, 2),
(239, N'Odoo', 2, 21795.0, N'Confirmada', '2026-12-01T09:00:00.0000000', 14208.54, N'Crédito', N'V-000239', 131091.46, 123505.0, 8),
(240, N'Tienda física', 4, 0.0, N'Confirmada', '2026-12-01T10:00:00.0000000', 862.83, N'Efectivo', N'V-000240', 6637.17, 7500.0, 3),
(241, N'Tienda física', 1, 0.0, N'Confirmada', '2026-12-01T11:30:00.0000000', 1610.62, N'Tarjeta', N'V-000241', 12389.38, 14000.0, 3);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Canal', N'ClienteId', N'Descuento', N'Estado', N'Fecha', N'Impuesto', N'MetodoPago', N'Numero', N'Subtotal', N'Total', N'VendedorId') AND [object_id] = OBJECT_ID(N'[ven].[Venta]'))
    SET IDENTITY_INSERT [ven].[Venta] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Descuento', N'PrecioUnitario', N'ProductoId', N'Total', N'VentaId') AND [object_id] = OBJECT_ID(N'[ven].[VentaDetalle]'))
    SET IDENTITY_INSERT [ven].[VentaDetalle] ON;
INSERT INTO [ven].[VentaDetalle] ([Id], [Cantidad], [Descuento], [PrecioUnitario], [ProductoId], [Total], [VentaId])
VALUES (1, 1, 0.0, 75300.0, 11, 75300.0, 233),
(2, 2, 0.0, 4000.0, 12, 8000.0, 233),
(10, 2, 0.0, 6250.0, 9, 12500.0, 237),
(11, 3, 0.0, 3000.0, 7, 9000.0, 237),
(12, 1, 0.0, 4000.0, 12, 4000.0, 237);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Descuento', N'PrecioUnitario', N'ProductoId', N'Total', N'VentaId') AND [object_id] = OBJECT_ID(N'[ven].[VentaDetalle]'))
    SET IDENTITY_INSERT [ven].[VentaDetalle] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Direccion', N'Estado', N'Fecha', N'Observacion', N'PedidoId', N'RepartidorId') AND [object_id] = OBJECT_ID(N'[log].[Entrega]'))
    SET IDENTITY_INSERT [log].[Entrega] ON;
INSERT INTO [log].[Entrega] ([Id], [Direccion], [Estado], [Fecha], [Observacion], [PedidoId], [RepartidorId])
VALUES (49, N'Ciudad Quesada, frente a la catedral', N'Reprogramada', '2026-11-30', N'Local cerrado, se reprograma', 117, 4),
(50, N'Alajuela centro, 100 m sur del mercado', N'Entregada', '2026-11-29', N'Recibió: encargado de bodega', 116, 4),
(52, N'Ciudad Quesada, frente a la catedral', N'Programada', '2026-12-01', NULL, 117, 4),
(53, N'San José, Escazú, Plaza Comercial local 4', N'Programada', '2026-12-02', NULL, 120, 4);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Direccion', N'Estado', N'Fecha', N'Observacion', N'PedidoId', N'RepartidorId') AND [object_id] = OBJECT_ID(N'[log].[Entrega]'))
    SET IDENTITY_INSERT [log].[Entrega] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] ON;
INSERT INTO [fac].[Factura] ([Id], [ClienteId], [Condicion], [Consecutivo], [EstadoHacienda], [Fecha], [Saldo], [Total], [Vencimiento], [VentaId])
VALUES (2, 3, N'Contado', N'00100001010000000234', N'Aceptada', '2026-11-28T12:05:00.0000000', 0.0, 146250.0, NULL, 234),
(3, 6, N'Crédito', N'00100001010000000236', N'Aceptada', '2026-11-30T09:05:00.0000000', 75600.0, 75600.0, '2026-12-30', 236),
(5, 2, N'Crédito', N'00100001010000000239', N'Procesando', '2026-12-01T09:05:00.0000000', 123505.0, 123505.0, '2026-12-31', 239),
(6, 4, N'Contado', N'00100001010000000240', N'Aceptada', '2026-12-01T10:05:00.0000000', 0.0, 7500.0, NULL, 240),
(7, 1, N'Contado', N'00100001010000000241', N'Aceptada', '2026-12-01T11:35:00.0000000', 0.0, 14000.0, NULL, 241);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'Condicion', N'Consecutivo', N'EstadoHacienda', N'Fecha', N'Saldo', N'Total', N'Vencimiento', N'VentaId') AND [object_id] = OBJECT_ID(N'[fac].[Factura]'))
    SET IDENTITY_INSERT [fac].[Factura] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FacturaId', N'Fecha', N'Metodo', N'Monto', N'Referencia') AND [object_id] = OBJECT_ID(N'[fac].[Pago]'))
    SET IDENTITY_INSERT [fac].[Pago] ON;
INSERT INTO [fac].[Pago] ([Id], [FacturaId], [Fecha], [Metodo], [Monto], [Referencia])
VALUES (1, 1, '2026-11-26T12:05:00.0000000', N'Tarjeta', 83300.0, NULL),
(3, 4, '2026-11-30T11:05:00.0000000', N'Tarjeta', 25500.0, NULL),
(6, 8, '2026-11-11T12:00:00.0000000', N'Transferencia', 29220.0, N'TRF-88213');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FacturaId', N'Fecha', N'Metodo', N'Monto', N'Referencia') AND [object_id] = OBJECT_ID(N'[fac].[Pago]'))
    SET IDENTITY_INSERT [fac].[Pago] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'PedidoId', N'PrecioUnitario', N'ProductoId', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[PedidoDetalle]'))
    SET IDENTITY_INSERT [ven].[PedidoDetalle] ON;
INSERT INTO [ven].[PedidoDetalle] ([Id], [Cantidad], [PedidoId], [PrecioUnitario], [ProductoId], [Total])
VALUES (2, 10, 116, 5000.0, 2, 45000.0),
(3, 10, 116, 2500.0, 4, 22500.0),
(4, 6, 117, 5000.0, 5, 27000.0),
(5, 10, 117, 1250.0, 6, 11250.0),
(9, 20, 120, 2000.0, 1, 34000.0),
(10, 10, 120, 3000.0, 7, 25500.0);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'PedidoId', N'PrecioUnitario', N'ProductoId', N'Total') AND [object_id] = OBJECT_ID(N'[ven].[PedidoDetalle]'))
    SET IDENTITY_INSERT [ven].[PedidoDetalle] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Descuento', N'PrecioUnitario', N'ProductoId', N'Total', N'VentaId') AND [object_id] = OBJECT_ID(N'[ven].[VentaDetalle]'))
    SET IDENTITY_INSERT [ven].[VentaDetalle] ON;
INSERT INTO [ven].[VentaDetalle] ([Id], [Cantidad], [Descuento], [PrecioUnitario], [ProductoId], [Total], [VentaId])
VALUES (3, 20, 10000.0, 5000.0, 2, 90000.0, 234),
(4, 15, 3750.0, 2500.0, 4, 33750.0, 234),
(5, 4, 2500.0, 6250.0, 9, 22500.0, 234),
(6, 1, 0.0, 4000.0, 12, 4000.0, 235),
(7, 10, 5000.0, 5000.0, 5, 45000.0, 236),
(8, 12, 2400.0, 2000.0, 1, 21600.0, 236),
(9, 8, 1000.0, 1250.0, 6, 9000.0, 236),
(13, 1, 0.0, 3500.0, 3, 3500.0, 238),
(14, 20, 6000.0, 2000.0, 1, 34000.0, 239),
(15, 6, 4500.0, 5000.0, 5, 25500.0, 239),
(16, 1, 11295.0, 75300.0, 11, 64005.0, 239),
(17, 5, 0.0, 1250.0, 8, 6250.0, 240),
(18, 1, 0.0, 1250.0, 6, 1250.0, 240),
(19, 2, 0.0, 5000.0, 5, 10000.0, 241),
(20, 1, 0.0, 4000.0, 12, 4000.0, 241);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cantidad', N'Descuento', N'PrecioUnitario', N'ProductoId', N'Total', N'VentaId') AND [object_id] = OBJECT_ID(N'[ven].[VentaDetalle]'))
    SET IDENTITY_INSERT [ven].[VentaDetalle] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FacturaId', N'Fecha', N'Metodo', N'Monto', N'Referencia') AND [object_id] = OBJECT_ID(N'[fac].[Pago]'))
    SET IDENTITY_INSERT [fac].[Pago] ON;
INSERT INTO [fac].[Pago] ([Id], [FacturaId], [Fecha], [Metodo], [Monto], [Referencia])
VALUES (2, 2, '2026-11-28T12:05:00.0000000', N'Transferencia', 146250.0, NULL),
(4, 6, '2026-12-01T10:05:00.0000000', N'Efectivo', 7500.0, NULL),
(5, 7, '2026-12-01T11:35:00.0000000', N'Tarjeta', 14000.0, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FacturaId', N'Fecha', N'Metodo', N'Monto', N'Referencia') AND [object_id] = OBJECT_ID(N'[fac].[Pago]'))
    SET IDENTITY_INSERT [fac].[Pago] OFF;

CREATE UNIQUE INDEX [IX_Categoria_Nombre] ON [inv].[Categoria] ([Nombre]);

CREATE UNIQUE INDEX [IX_Cliente_Identificacion] ON [cli].[Cliente] ([Identificacion]);

CREATE INDEX [IX_Cliente_ListaPreciosId] ON [cli].[Cliente] ([ListaPreciosId]);

CREATE UNIQUE INDEX [IX_Comision_VendedorId_Periodo] ON [fac].[Comision] ([VendedorId], [Periodo]);

CREATE UNIQUE INDEX [IX_Cultivo_Codigo] ON [pro].[Cultivo] ([Codigo]);

CREATE INDEX [IX_Cultivo_EspacioId] ON [pro].[Cultivo] ([EspacioId]);

CREATE INDEX [IX_Cultivo_EspecieId] ON [pro].[Cultivo] ([EspecieId]);

CREATE INDEX [IX_Dispositivo_AcuarioId] ON [ia].[Dispositivo] ([AcuarioId]);

CREATE INDEX [IX_Entrega_PedidoId] ON [log].[Entrega] ([PedidoId]);

CREATE INDEX [IX_Entrega_RepartidorId_Fecha] ON [log].[Entrega] ([RepartidorId], [Fecha]);

CREATE INDEX [IX_ErrorSincronizacion_SincronizacionId] ON [intg].[ErrorSincronizacion] ([SincronizacionId]);

CREATE UNIQUE INDEX [IX_EspacioProduccion_Nombre] ON [pro].[EspacioProduccion] ([Nombre]);

CREATE UNIQUE INDEX [IX_Especie_NombreCientifico] ON [pro].[Especie] ([NombreCientifico]);

CREATE INDEX [IX_Existencia_UbicacionId] ON [inv].[Existencia] ([UbicacionId]);

CREATE INDEX [IX_Factura_ClienteId] ON [fac].[Factura] ([ClienteId]);

CREATE UNIQUE INDEX [IX_Factura_Consecutivo] ON [fac].[Factura] ([Consecutivo]);

CREATE INDEX [IX_Factura_VentaId] ON [fac].[Factura] ([VentaId]);

CREATE UNIQUE INDEX [IX_FuncionAgente_Codigo] ON [ia].[FuncionAgente] ([Codigo]);

CREATE INDEX [IX_LecturaAmbiental_AcuarioId_Fecha] ON [ia].[LecturaAmbiental] ([AcuarioId], [Fecha]);

CREATE UNIQUE INDEX [IX_ListaPrecios_Nombre] ON [cli].[ListaPrecios] ([Nombre]);

CREATE INDEX [IX_MovimientoInventario_ProductoId_Fecha] ON [inv].[MovimientoInventario] ([ProductoId], [Fecha]);

CREATE INDEX [IX_MovimientoInventario_UbicacionId] ON [inv].[MovimientoInventario] ([UbicacionId]);

CREATE INDEX [IX_MovimientoInventario_UsuarioId] ON [inv].[MovimientoInventario] ([UsuarioId]);

CREATE UNIQUE INDEX [IX_OrdenCompra_Numero] ON [inv].[OrdenCompra] ([Numero]);

CREATE INDEX [IX_OrdenCompra_ProveedorId] ON [inv].[OrdenCompra] ([ProveedorId]);

CREATE INDEX [IX_OrdenCompraDetalle_OrdenCompraId] ON [inv].[OrdenCompraDetalle] ([OrdenCompraId]);

CREATE INDEX [IX_OrdenCompraDetalle_ProductoId] ON [inv].[OrdenCompraDetalle] ([ProductoId]);

CREATE INDEX [IX_Pago_FacturaId] ON [fac].[Pago] ([FacturaId]);

CREATE INDEX [IX_Pedido_ClienteId] ON [ven].[Pedido] ([ClienteId]);

CREATE UNIQUE INDEX [IX_Pedido_Numero] ON [ven].[Pedido] ([Numero]);

CREATE INDEX [IX_PedidoDetalle_PedidoId] ON [ven].[PedidoDetalle] ([PedidoId]);

CREATE INDEX [IX_PedidoDetalle_ProductoId] ON [ven].[PedidoDetalle] ([ProductoId]);

CREATE INDEX [IX_Producto_CategoriaId] ON [inv].[Producto] ([CategoriaId]);

CREATE UNIQUE INDEX [IX_Producto_Codigo] ON [inv].[Producto] ([Codigo]);

CREATE UNIQUE INDEX [IX_Proveedor_Identificacion] ON [inv].[Proveedor] ([Identificacion]);

CREATE UNIQUE INDEX [IX_Rol_Nombre] ON [seg].[Rol] ([Nombre]);

CREATE INDEX [IX_Sincronizacion_Fecha] ON [intg].[Sincronizacion] ([Fecha]);

CREATE UNIQUE INDEX [IX_Ubicacion_Nombre] ON [inv].[Ubicacion] ([Nombre]);

CREATE UNIQUE INDEX [IX_Usuario_Correo] ON [seg].[Usuario] ([Correo]);

CREATE UNIQUE INDEX [IX_Usuario_NombreUsuario] ON [seg].[Usuario] ([NombreUsuario]);

CREATE INDEX [IX_Usuario_RolId] ON [seg].[Usuario] ([RolId]);

CREATE INDEX [IX_Venta_ClienteId] ON [ven].[Venta] ([ClienteId]);

CREATE INDEX [IX_Venta_Fecha] ON [ven].[Venta] ([Fecha]);

CREATE UNIQUE INDEX [IX_Venta_Numero] ON [ven].[Venta] ([Numero]);

CREATE INDEX [IX_Venta_VendedorId] ON [ven].[Venta] ([VendedorId]);

CREATE INDEX [IX_VentaDetalle_ProductoId] ON [ven].[VentaDetalle] ([ProductoId]);

CREATE INDEX [IX_VentaDetalle_VentaId] ON [ven].[VentaDetalle] ([VentaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261202072627_Inicial', N'10.0.15');

COMMIT;
GO

