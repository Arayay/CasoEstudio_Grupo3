# Cfarm · Sistema Integral de Gestión — Capa de presentación (prototipo)

Prototipo navegable de la **capa de presentación** del Sistema Integral de Gestión para Cfarm (CR-Aquarium Plants), construido con el escenario 1 del IN02 y la arquitectura del DN01:

- **C# 14 / .NET 10**
- **ASP.NET Core 10 MVC** con vistas **Razor** (HTML, CSS y JavaScript)
- Autenticación por cookie y **autorización por rol validada en el servidor**

> Es un prototipo: usa **datos de demostración en memoria** (`Services/DatosDemo.cs`). Todavía no hay Entity Framework Core ni SQL Server; los cambios se pierden al reiniciar.

## Cómo ejecutarlo

### Opción A · Visual Studio 2026
1. Abrir `Cfarm.slnx`.
2. Seleccionar el perfil **https** y presionar **F5**.

### Opción B · Terminal
Requiere el **.NET 10 SDK**.

```powershell
dotnet run --project src/Cfarm.Web
```

Abrir `https://localhost:7180` (o `http://localhost:5180`).

## Usuarios de demostración

Todos usan la contraseña **`Cfarm2026!`** (solo para el prototipo).

| Usuario | Rol | Qué ve en el menú |
|---|---|---|
| `admin` | Administrador | Todos los módulos |
| `colaborador` | Colaborador | Producción, inventario, ventas, clientes, entregas, integraciones |
| `vendedor` | Vendedor | Inventario (existencias), ventas, clientes, entregas, integraciones |
| `repartidor` | Repartidor | Mis entregas |
| `inventario` | Encargado de inventario | Movimientos de producto |
| `facturacion` | Usuario de facturación | Facturas electrónicas |
| `financiero` | Usuario financiero | Cuentas por cobrar y comisiones |

Para comprobar la seguridad: inicie sesión como `vendedor` y escriba en la barra de direcciones `/Usuarios`. El servidor rechaza la solicitud y muestra "Acceso denegado".

## Pantallas y su historia de usuario

| Módulo | Pantalla | Ruta | HU |
|---|---|---|---|
| — | Iniciar sesión / Recuperar contraseña | `/Cuenta/Login` | GDU-004, GDU-005 |
| — | Inicio (indicadores y alertas) | `/` | REP-002 |
| 1 · IA y Acuarios | Monitoreo de acuarios | `/Core` | COR-002, COR-004, COR-006 |
| 1 · IA y Acuarios | Historial del acuario (gráficos) | `/Core/Acuario/1` | COR-002, COR-005 |
| 1 · IA y Acuarios | Agente de IA y programación | `/Core/Agente` | COR-001 |
| 2 · Producción | Cultivos | `/Produccion` | PRO-011 a PRO-018 |
| 2 · Producción | Registrar cultivo (formulario funcional) | `/Produccion/Registrar` | PRO-011 |
| 2 · Producción | Especies | `/Produccion/Especies` | PRO-001 a PRO-004 |
| 3 · Inventario | Existencias (físico / reservado / disponible) | `/Inventario` | INV-028 |
| 3 · Inventario | Productos | `/Inventario/Productos` | INV-001 a INV-004 |
| 3 · Inventario | Registrar producto (valida código duplicado) | `/Inventario/NuevoProducto` | INV-001 |
| 3 · Inventario | Órdenes de compra | `/Inventario/OrdenesCompra` | INV-009 a INV-011 |
| 4 · Ventas | Punto de venta (interactivo) | `/Ventas/PuntoDeVenta` | VEN-001, VEN-010 |
| 4 · Ventas | Ventas | `/Ventas` | VEN-002 a VEN-004 |
| 4 · Ventas | Pedidos | `/Ventas/Pedidos` | VEN-011, VEN-012 |
| 5 · Clientes | Clientes y mayoristas | `/Clientes` | CLI-001 a CLI-012 |
| 6 · Facturación | Facturas electrónicas | `/Facturacion` | FAE-001 a FAE-003 |
| 6 · Facturación | Cuentas por cobrar | `/Facturacion/CuentasPorCobrar` | FAE-004, FAE-005 |
| 6 · Facturación | Comisiones | `/Facturacion/Comisiones` | FAE-006, FAE-007 |
| 7 · Entregas | Entregas | `/Logistica` | LOG-001 a LOG-008 |
| 7 · Entregas | Mis entregas (repartidor) | `/Logistica/MisEntregas` | LOG-003, LOG-005 |
| 8 · Reportes | Indicadores de ventas | `/Reportes` | REP-001, REP-002 |
| 8 · Reportes | Movimientos de producto | `/Reportes/Movimientos` | REP-003 |
| 9 · Usuarios | Usuarios | `/Usuarios` | GDU-001 a GDU-003, GDU-007 |
| 9 · Usuarios | Roles y permisos (matriz) | `/Usuarios/Roles` | GDU-003, GDU-006 |
| 10 · Integraciones | Mi Pyme Store y Odoo | `/Integraciones` | ISS-001 a ISS-006 |

Los botones marcados como deshabilitados ("Disponible en el desarrollo del módulo") representan funciones que se construirán más adelante.

## Estructura

```
Cfarm.slnx
src/Cfarm.Web/
├── Controllers/        Un controlador por módulo; [Authorize(Roles = ...)] valida el rol en el servidor
├── Models/
│   ├── Entidades.cs    Registros simplificados del modelo de datos
│   └── ViewModels.cs   Modelos de vista y formularios con validaciones (DataAnnotations)
├── Services/
│   └── DatosDemo.cs    Datos de demostración (luego: servicios de aplicación + EF Core + SQL Server)
├── Infrastructure/
│   ├── Roles.cs        Roles y matriz de acceso por módulo
│   ├── Modulos.cs      Menú: 10 módulos y sus pantallas
│   ├── Fmt.cs          Formatos ₡, dd/MM/aaaa y 24 h
│   ├── GraficoSvg.cs   Gráficos de líneas generados en el servidor
│   └── HtmlExtensions.cs  Iconos y etiquetas de estado
├── Views/              Vistas Razor (.cshtml); Shared/_Layout.cshtml = encabezado + menú + área de trabajo
└── wwwroot/            css/site.css (paleta del DN01), js/site.js, js/pos.js
```

## Criterios del DN01 aplicados

- **Arquitectura por capas:** las vistas solo muestran y recogen datos; los controladores llaman al servicio; ninguna vista accede a datos directamente.
- **Seguridad:** el menú muestra solo lo permitido para el rol, y además cada controlador valida el rol en el servidor (ocultar una opción no reemplaza la validación).
- **Diseño (4.5.2), alineado con la identidad de cfarmcr.com:** títulos en Oswald (28 / 20 px) y texto en Roboto 16 px, con Arial como respaldo. Barra superior grafito `#1F1F21` con franja verde `#52984D` y menú lateral `#00080D`. Logotipo con la C roja `#E00818` y la R azul `#2070B8`. Acciones principales en verde `#3E7B3A`, enlaces en azul `#2070B8` y texto en `#1F1F21`. Fondos `#F2F4F1` y `#FFFFFF`, bordes `#777777`, advertencia `#92400E` y error `#C8101E`. Botones redondeados como los del sitio, iconos SVG de 20–24 px y controles de 44 × 44 px como mínimo.
- **Formularios (4.5.1):** etiqueta visible, asterisco y "Campo obligatorio", error junto al campo, botón deshabilitado mientras se procesa y mensaje de éxito solo después de que confirma el servidor.
- **Responsivo:** en pantallas pequeñas el menú se contrae y las tablas se desplazan horizontalmente dentro de su área.
- **Formatos:** fechas `dd/MM/aaaa`, hora de 24 h y montos en ₡.

## Siguientes pasos sugeridos

1. Revisar el prototipo con Cfarm y ajustar pantallas, campos y nombres.
2. Separar la solución en capas: `Cfarm.Web` (presentación), `Cfarm.Application` (servicios y reglas), `Cfarm.Data` (EF Core 10 + SQL Server) y `Cfarm.Worker` (Worker Service para el agente de IA y las sincronizaciones).
3. Sustituir `DatosDemo` por servicios reales y el inicio de sesión por contraseñas con hash y bloqueo por intentos fallidos (RNF-003, RNF-010).
