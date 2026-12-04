using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

/// <summary>
/// Altas, cambios y cambios de estado de los módulos, en memoria. Cada operación valida las reglas
/// del negocio, deja el cambio en la bitácora y devuelve un mensaje de error o null si se guardó.
/// </summary>
public partial class DatosDemo
{
    public const decimal Impuesto = 0.13m;

    public Dictionary<int, List<LineaDetalle>> DetalleVentas { get; } = [];
    public Dictionary<int, List<LineaDetalle>> DetallePedidos { get; } = [];
    public Dictionary<int, List<LineaDetalle>> LineasOrden { get; } = [];
    public List<HistorialEntrega> HistorialEntregas { get; } = [];
    public List<Pago> Pagos { get; } = [];
    public Dictionary<string, (string Reglas, string? Ejemplos)> ReglasAgente { get; } = [];

    private void SembrarOperaciones(DateTime ahora)
    {
        var hoy = DateOnly.FromDateTime(ahora);
        // Pedidos a domicilio que aún no tienen entrega (LOG-001: "Pedidos por despachar").
        Pedidos.Add(new(121, "P-000121", ahora.AddHours(-2), "Mascotas Felices Ltda.", "Odoo", "Domicilio", hoy, 64_500, "Listo para despacho",
            "Alajuela centro, 100 m sur del mercado"));
        Pedidos.Add(new(122, "P-000122", ahora.AddMinutes(-50), "María Fernández", "Mi Pyme Store", "Domicilio", hoy.AddDays(2), 18_300, "Preparación",
            "Cartago, Tres Ríos, Residencial Monserrat casa 12"));

        foreach (var e in Entregas)
        {
            HistorialEntregas.Add(new(e.Id, e.Fecha.ToDateTime(new TimeOnly(8, 0)).AddDays(-1), "admin", "Programada", $"Asignada a {e.ResponsableNombre}"));
            if (e.Estado is "En ruta" or "Entregada")
                HistorialEntregas.Add(new(e.Id, e.Fecha.ToDateTime(new TimeOnly(9, 30)), e.Responsable, "En ruta", "Salió a ruta"));
            if (e.Estado == "Entregada")
                HistorialEntregas.Add(new(e.Id, e.Fecha.ToDateTime(new TimeOnly(11, 15)), e.Responsable, "Entregada", e.Observacion ?? ""));
            if (e.Estado == "Reprogramada")
                HistorialEntregas.Add(new(e.Id, e.Fecha.ToDateTime(new TimeOnly(10, 40)), e.Responsable, "No entregada", e.Observacion ?? ""));
        }

        foreach (var f in FuncionesAgente)
            ReglasAgente[f.Codigo] = ("Usar solo lecturas de los últimos 60 minutos. Ignorar valores fuera del rango físico del sensor.",
                "Temperatura 31,2 °C en Cuarentena → alerta \"fuera de rango\".");
    }

    private static string Quien(Usuario actor) => actor.NombreUsuario;

    // ---------- Existencias ----------

    private void MoverExistencia(int productoId, string ubicacion, int fisica, int reservada)
    {
        var i = Existencias.FindIndex(e => e.ProductoId == productoId && e.Ubicacion == ubicacion);
        if (i < 0) Existencias.Add(new(productoId, ubicacion, Math.Max(0, fisica), Math.Max(0, reservada)));
        else Existencias[i] = Existencias[i] with
        {
            Fisica = Math.Max(0, Existencias[i].Fisica + fisica),
            Reservada = Math.Max(0, Existencias[i].Reservada + reservada)
        };
    }

    public int Disponible(int productoId) => Existencias.Where(e => e.ProductoId == productoId).Sum(e => e.Disponible);

    /// <summary>Descuenta de las ubicaciones con disponible, en orden.</summary>
    private void Descontar(int productoId, int cantidad, string tipo, string referencia, Usuario actor, bool desdeReserva)
    {
        var restante = cantidad;
        foreach (var e in Existencias.Where(e => e.ProductoId == productoId).OrderByDescending(e => desdeReserva ? e.Reservada : e.Disponible).ToList())
        {
            if (restante == 0) break;
            var toma = Math.Min(restante, desdeReserva ? Math.Max(e.Reservada, e.Fisica) : e.Disponible);
            if (toma <= 0) continue;
            MoverExistencia(productoId, e.Ubicacion, -toma, desdeReserva ? -Math.Min(toma, e.Reservada) : 0);
            Movimientos.Add(new(DateTime.Now, productoId, tipo, -toma, e.Ubicacion, referencia, Quien(actor)));
            restante -= toma;
        }
    }

    private void Reservar(int productoId, int cantidad, bool liberar)
    {
        var restante = cantidad;
        foreach (var e in Existencias.Where(e => e.ProductoId == productoId).OrderByDescending(e => liberar ? e.Reservada : e.Disponible).ToList())
        {
            if (restante == 0) break;
            var toma = Math.Min(restante, liberar ? e.Reservada : e.Disponible);
            if (toma <= 0) continue;
            MoverExistencia(productoId, e.Ubicacion, 0, liberar ? -toma : toma);
            restante -= toma;
        }
    }

    // ---------- Producción ----------

    public string? GuardarEspecie(EspecieForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            if (Especies.Any(e => e.Id != f.Id && string.Equals(e.NombreCientifico.Trim(), f.NombreCientifico.Trim(), StringComparison.OrdinalIgnoreCase)))
                return "Ya existe una especie con ese nombre científico.";
            if (f.Id is int id)
            {
                var i = Especies.FindIndex(e => e.Id == id);
                if (i < 0) return "La especie no existe.";
                Especies[i] = Especies[i] with { NombreCientifico = f.NombreCientifico.Trim(), NombreComun = f.NombreComun.Trim(), DiasEstimados = f.DiasEstimados!.Value };
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Produccion, "UPDATE", "ESPECIE", id.ToString(), $"Especie {f.NombreCientifico.Trim()} modificada");
            }
            else
            {
                var nueva = new Especie(Especies.Max(e => e.Id) + 1, f.NombreCientifico.Trim(), f.NombreComun.Trim(), f.DiasEstimados!.Value, true);
                Especies.Add(nueva);
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Produccion, "INSERT", "ESPECIE", nueva.Id.ToString(), $"Especie {nueva.NombreCientifico} registrada");
            }
            return null;
        }
    }

    public string? CambiarEstadoEspecie(int id, bool activa, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Especies.FindIndex(e => e.Id == id);
            if (i < 0) return "La especie no existe.";
            Especies[i] = Especies[i] with { Activa = activa };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Produccion, "UPDATE", "ESPECIE", id.ToString(),
                $"Especie {Especies[i].NombreComun} {(activa ? "activada" : "desactivada")}");
            return null;
        }
    }

    public void AnotarCultivoNuevo(Cultivo c, Usuario actor) =>
        AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Produccion, "INSERT", "CULTIVO", c.Codigo, $"Cultivo de {c.Especie}, {c.CantidadPlantada} unidades");

    public string? ActualizarCultivo(EtapaCultivoForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Cultivos.FindIndex(c => c.Id == f.Id);
            if (i < 0) return "El cultivo no existe.";
            var c = Cultivos[i];
            if (c.Estado != "En proceso") return "Solo se actualizan cultivos en proceso.";
            var vivas = c.CantidadPlantada - c.Perdidas - c.Cosechadas;
            if (f.PerdidasNuevas + f.CosechadasNuevas > vivas)
                return $"Pérdidas y cosechas no pueden superar las {vivas} unidades vivas del cultivo.";

            var cosecha = f.CosechadasNuevas;
            Cultivos[i] = c with
            {
                Etapa = f.Etapa, Perdidas = c.Perdidas + f.PerdidasNuevas, Cosechadas = c.Cosechadas + cosecha,
                Ingresadas = c.Ingresadas + cosecha, Estado = f.Finalizar ? "Finalizado" : c.Estado
            };

            // La cosecha ingresa al inventario del producto de la misma especie, si existe.
            var producto = Productos.FirstOrDefault(p => p.Nombre.Contains(c.Especie, StringComparison.OrdinalIgnoreCase));
            if (cosecha > 0 && producto is not null)
            {
                MoverExistencia(producto.Id, "Área de venta", cosecha, 0);
                Movimientos.Add(new(DateTime.Now, producto.Id, "Ingreso de cosecha", cosecha, "Área de venta", c.Codigo, Quien(actor)));
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "INSERT", "MOVIMIENTO_INVENTARIO", c.Codigo, $"Ingreso de cosecha de {producto.Codigo}: {cosecha} unidades");
            }
            var detalle = new List<string>();
            if (c.Etapa != f.Etapa) detalle.Add($"Etapa: {c.Etapa} → {f.Etapa}");
            if (f.PerdidasNuevas > 0) detalle.Add($"Pérdidas: +{f.PerdidasNuevas}");
            if (cosecha > 0) detalle.Add($"Cosecha: +{cosecha}");
            if (f.Finalizar) detalle.Add("Estado: En proceso → Finalizado");
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Produccion, "UPDATE", "CULTIVO", c.Codigo, detalle.Count == 0 ? "Sin cambios" : string.Join("; ", detalle));
            return null;
        }
    }

    // ---------- Inventario ----------

    public void AnotarProductoNuevo(Producto p, Usuario actor) =>
        AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "INSERT", "PRODUCTO", p.Codigo, $"Producto {p.Nombre}, precio {Fmt.Crc(p.PrecioDetalle)}");

    public string? ModificarProducto(ProductoForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Productos.FindIndex(p => p.Id == f.Id);
            if (i < 0) return "El producto no existe.";
            var antes = Productos[i];
            Productos[i] = antes with
            {
                Codigo = f.Codigo.Trim().ToUpperInvariant(), Nombre = f.Nombre.Trim(), Categoria = f.Categoria,
                PrecioDetalle = f.PrecioDetalle!.Value, CostoUnitario = f.CostoUnitario!.Value
            };
            var cambios = new List<string>();
            if (antes.PrecioDetalle != f.PrecioDetalle) cambios.Add($"Precio: {Fmt.Crc(antes.PrecioDetalle)} → {Fmt.Crc(f.PrecioDetalle.Value)}");
            if (antes.CostoUnitario != f.CostoUnitario) cambios.Add($"Costo: {Fmt.Crc(antes.CostoUnitario)} → {Fmt.Crc(f.CostoUnitario.Value)}");
            if (antes.Nombre != f.Nombre.Trim()) cambios.Add($"Nombre: {antes.Nombre} → {f.Nombre.Trim()}");
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "UPDATE", "PRODUCTO", Productos[i].Codigo,
                cambios.Count == 0 ? "Datos del producto actualizados" : string.Join("; ", cambios));
            return null;
        }
    }

    public string? CambiarEstadoProducto(int id, bool activo, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Productos.FindIndex(p => p.Id == id);
            if (i < 0) return "El producto no existe.";
            if (!activo && Existencias.Any(e => e.ProductoId == id && (e.Fisica > 0 || e.Reservada > 0)))
                return $"{Productos[i].Codigo} tiene existencias o reservas activas y no puede desactivarse.";
            Productos[i] = Productos[i] with { Activo = activo };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "UPDATE", "PRODUCTO", Productos[i].Codigo, activo ? "Producto activado" : "Producto desactivado");
            return null;
        }
    }

    public OrdenCompra CrearOrdenCompra(string proveedor, List<LineaDetalle> lineas, Usuario actor)
    {
        lock (_bloqueo)
        {
            var id = OrdenesCompra.Max(o => o.Id) + 1;
            var orden = new OrdenCompra(id, $"OC-{44 + id:0000}", DateOnly.FromDateTime(DateTime.Today), proveedor.Trim(), lineas.Count, lineas.Sum(l => l.Importe), "Enviada");
            OrdenesCompra.Add(orden);
            LineasOrden[id] = lineas;
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "INSERT", "ORDEN_COMPRA", orden.Numero, $"Orden a {orden.Proveedor} por {Fmt.Crc(orden.Total)}");
            return orden;
        }
    }

    public string? RecibirOrden(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = OrdenesCompra.FindIndex(o => o.Id == id);
            if (i < 0) return "La orden no existe.";
            var o = OrdenesCompra[i];
            if (o.Estado is not ("Enviada" or "Parcial")) return "Solo se reciben órdenes enviadas o parciales.";
            var recepcion = $"REC-{42 + Movimientos.Count(m => m.Tipo == "Entrada por recepción"):0000}";
            foreach (var l in LineasOrden.GetValueOrDefault(id) ?? [])
            {
                MoverExistencia(l.ProductoId, "Bodega", l.Cantidad, 0);
                Movimientos.Add(new(DateTime.Now, l.ProductoId, "Entrada por recepción", l.Cantidad, "Bodega", recepcion, Quien(actor)));
            }
            OrdenesCompra[i] = o with { Estado = "Recibida" };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "INSERT", "RECEPCION", recepcion, $"Recepción total de {o.Numero}");
            return null;
        }
    }

    public string? CancelarOrden(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = OrdenesCompra.FindIndex(o => o.Id == id);
            if (i < 0) return "La orden no existe.";
            if (OrdenesCompra[i].Estado != "Enviada") return "Solo se cancelan órdenes enviadas sin recepciones.";
            OrdenesCompra[i] = OrdenesCompra[i] with { Estado = "Cancelada" };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Inventario, "UPDATE", "ORDEN_COMPRA", OrdenesCompra[i].Numero, "Estado: Enviada → Cancelada");
            return null;
        }
    }

    // ---------- Clientes ----------

    public string? GuardarCliente(ClienteForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var cedula = f.Cedula.Trim();
            if (Clientes.Any(c => c.Id != f.Id && c.Cedula.Replace("-", "") == cedula.Replace("-", "")))
                return "Ya existe un cliente con esa cédula.";
            var mayorista = f.Tipo == "Mayorista";
            var lista = mayorista ? f.ListaPrecios : null;
            var descuento = lista switch { "Mayorista A" => 15m, "Mayorista B" => 10m, _ => 0m };
            var limite = mayorista ? f.LimiteCredito ?? 0 : 0;

            if (f.Id is int id)
            {
                var i = Clientes.FindIndex(c => c.Id == id);
                if (i < 0) return "El cliente no existe.";
                if (limite < Clientes[i].SaldoPendiente) return $"El límite no puede ser menor que el saldo pendiente ({Fmt.Crc(Clientes[i].SaldoPendiente)}).";
                Clientes[i] = Clientes[i] with
                {
                    Cedula = cedula, Nombre = f.Nombre.Trim(), Telefono = f.Telefono.Trim(), Correo = f.Correo.Trim(),
                    Tipo = f.Tipo, ListaPrecios = lista, DescuentoLista = descuento, LimiteCredito = limite
                };
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Clientes, "UPDATE", "CLIENTE", id.ToString(), $"Cliente {f.Nombre.Trim()} modificado");
            }
            else
            {
                var nuevo = new Cliente(Clientes.Max(c => c.Id) + 1, cedula, f.Nombre.Trim(), f.Telefono.Trim(), f.Correo.Trim(), f.Tipo, lista, descuento, limite, 0, true);
                Clientes.Add(nuevo);
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Clientes, "INSERT", "CLIENTE", nuevo.Id.ToString(), $"Cliente {nuevo.Nombre} ({nuevo.Tipo})");
            }
            return null;
        }
    }

    public string? CambiarEstadoCliente(int id, bool activo, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Clientes.FindIndex(c => c.Id == id);
            if (i < 0) return "El cliente no existe.";
            if (!activo && Clientes[i].SaldoPendiente > 0) return "El cliente tiene saldo pendiente y no puede desactivarse.";
            Clientes[i] = Clientes[i] with { Activo = activo };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Clientes, "UPDATE", "CLIENTE", id.ToString(), activo ? "Cliente activado" : "Cliente desactivado");
            return null;
        }
    }

    // ---------- Ventas (VEN-013: cobro con vuelto) ----------

    public (Venta? Venta, string? Error) RegistrarVenta(List<(int ProductoId, int Cantidad)> lineas, int? clienteId, string metodoPago, decimal? montoRecibido, Usuario actor)
    {
        lock (_bloqueo)
        {
            var cliente = clienteId is int cid ? Clientes.FirstOrDefault(c => c.Id == cid && c.Activo) : null;
            if (clienteId is not null && cliente is null) return (null, "El cliente no existe o está inactivo.");

            var detalle = new List<LineaDetalle>();
            foreach (var (pid, cantidad) in lineas.GroupBy(l => l.ProductoId).Select(g => (g.Key, g.Sum(x => x.Cantidad))))
            {
                var p = Productos.FirstOrDefault(x => x.Id == pid && x.Activo);
                if (p is null) return (null, "Uno de los productos ya no está disponible.");
                if (Disponible(pid) < cantidad) return (null, $"{p.Nombre}: solo hay {Disponible(pid)} unidades disponibles.");
                detalle.Add(new(pid, p.Nombre, cantidad, p.PrecioDetalle));
            }

            var subtotal = detalle.Sum(l => l.Importe);
            var descuento = Math.Round(subtotal * (cliente?.DescuentoLista ?? 0) / 100m, 2);
            var total = Math.Round((subtotal - descuento) * (1 + Impuesto), 2);

            decimal? vuelto = null;
            if (metodoPago == "Efectivo")
            {
                if (montoRecibido is null || montoRecibido < total) return (null, $"El monto recibido debe cubrir el total de {Fmt.Crc(total)}.");
                vuelto = montoRecibido - total;
            }
            else montoRecibido = null;

            if (metodoPago == "Crédito" && (cliente is null || cliente.LimiteCredito - cliente.SaldoPendiente < total))
                return (null, "El cliente no tiene crédito disponible suficiente.");

            var id = Ventas.Max(v => v.Id) + 1;
            var venta = new Venta(id, $"V-{id:000000}", DateTime.Now, cliente?.Nombre ?? "Cliente de contado", actor.NombreCompleto, "Tienda física",
                metodoPago, total, "Confirmada", montoRecibido, vuelto);
            Ventas.Add(venta);
            DetalleVentas[id] = detalle;
            foreach (var l in detalle) Descontar(l.ProductoId, l.Cantidad, "Salida por venta", venta.Numero, actor, false);
            if (metodoPago == "Crédito") AjustarSaldoCliente(cliente!.Nombre, total);

            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "INSERT", "VENTA", venta.Numero,
                $"Total {Fmt.Crc(total)}, {metodoPago}" + (vuelto is decimal v ? $", recibido {Fmt.Crc(montoRecibido!.Value)}, vuelto {Fmt.Crc(v)}" : ""));
            return (venta, null);
        }
    }

    public string? ConfirmarVenta(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Ventas.FindIndex(v => v.Id == id);
            if (i < 0) return "La venta no existe.";
            if (Ventas[i].Estado != "Abierta") return "Solo se confirman ventas abiertas.";
            Ventas[i] = Ventas[i] with { Estado = "Confirmada" };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "UPDATE", "VENTA", Ventas[i].Numero, "Estado: Abierta → Confirmada");
            return null;
        }
    }

    public string? AnularVenta(int id, string motivo, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Ventas.FindIndex(v => v.Id == id);
            if (i < 0) return "La venta no existe.";
            var v = Ventas[i];
            if (v.Estado != "Confirmada") return "Solo se anulan ventas confirmadas.";
            if (Facturas.Any(f => f.Consecutivo.EndsWith($"{v.Id:0000000000}") && f.EstadoHacienda == "Aceptada" && f.Saldo < f.Total))
                return "La venta tiene una factura con pagos registrados; corrija primero el pago.";
            Ventas[i] = v with { Estado = "Anulada", MotivoAnulacion = motivo.Trim() };
            if (v.MetodoPago == "Crédito") AjustarSaldoCliente(v.Cliente, -v.Total);
            foreach (var l in DetalleVentas.GetValueOrDefault(id) ?? [])
            {
                MoverExistencia(l.ProductoId, "Área de venta", l.Cantidad, 0);
                Movimientos.Add(new(DateTime.Now, l.ProductoId, "Entrada por anulación", l.Cantidad, "Área de venta", v.Numero, Quien(actor)));
            }
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "UPDATE", "VENTA", v.Numero, $"Venta anulada. Motivo: {motivo.Trim()}");
            return null;
        }
    }

    // ---------- Pedidos ----------

    public (Pedido? Pedido, string? Error) RegistrarPedido(PedidoForm f, List<(int ProductoId, int Cantidad)> lineas, Usuario actor)
    {
        lock (_bloqueo)
        {
            var cliente = Clientes.FirstOrDefault(c => c.Id == f.ClienteId && c.Activo);
            if (cliente is null) return (null, "El cliente no existe o está inactivo.");
            var detalle = new List<LineaDetalle>();
            foreach (var (pid, cantidad) in lineas.GroupBy(l => l.ProductoId).Select(g => (g.Key, g.Sum(x => x.Cantidad))))
            {
                var p = Productos.FirstOrDefault(x => x.Id == pid && x.Activo);
                if (p is null) return (null, "Uno de los productos ya no está disponible.");
                if (Disponible(pid) < cantidad) return (null, $"{p.Nombre}: solo hay {Disponible(pid)} unidades disponibles para reservar.");
                detalle.Add(new(pid, p.Nombre, cantidad, Math.Round(p.PrecioDetalle * (1 - cliente.DescuentoLista / 100m), 2)));
            }
            var total = Math.Round(detalle.Sum(l => l.Importe) * (1 + Impuesto), 2);
            var id = Pedidos.Max(p => p.Id) + 1;
            var pedido = new Pedido(id, $"P-{id:000000}", DateTime.Now, cliente.Nombre, f.Origen, f.TipoEntrega,
                DateOnly.FromDateTime(f.FechaAcordada!.Value), total, "Pendiente",
                f.TipoEntrega == "Domicilio" ? f.Direccion?.Trim() : null, string.IsNullOrWhiteSpace(f.Observaciones) ? null : f.Observaciones.Trim());
            Pedidos.Add(pedido);
            DetallePedidos[id] = detalle;
            foreach (var l in detalle) Reservar(l.ProductoId, l.Cantidad, false);
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "INSERT", "PEDIDO", pedido.Numero, $"Pedido de {cliente.Nombre} por {Fmt.Crc(total)}; reserva de {detalle.Sum(l => l.Cantidad)} unidades");
            return (pedido, null);
        }
    }

    /// <summary>Pendiente → Preparación → Listo para retiro / Listo para despacho.</summary>
    public string? AvanzarPedido(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Pedidos.FindIndex(p => p.Id == id);
            if (i < 0) return "El pedido no existe.";
            var p = Pedidos[i];
            var siguiente = p.Estado switch
            {
                "Pendiente" => "Preparación",
                "Preparación" => p.TipoEntrega == "Domicilio" ? "Listo para despacho" : "Listo para retiro",
                _ => null
            };
            if (siguiente is null) return "El pedido no puede avanzar desde su estado actual.";
            Pedidos[i] = p with { Estado = siguiente };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "UPDATE", "PEDIDO", p.Numero, $"Estado: {p.Estado} → {siguiente}");
            return null;
        }
    }

    public string? RegistrarRetiro(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Pedidos.FindIndex(p => p.Id == id);
            if (i < 0) return "El pedido no existe.";
            var p = Pedidos[i];
            if (p.Estado != "Listo para retiro") return "El pedido no está listo para retiro.";
            CompletarPedido(i, actor);
            return null;
        }
    }

    private void CompletarPedido(int i, Usuario actor)
    {
        var p = Pedidos[i];
        foreach (var l in DetallePedidos.GetValueOrDefault(p.Id) ?? [])
            Descontar(l.ProductoId, l.Cantidad, p.TipoEntrega == "Retiro" ? "Salida por retiro de pedido" : "Salida por entrega de pedido", p.Numero, actor, true);
        Pedidos[i] = p with { Estado = "Completado" };
        AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "UPDATE", "PEDIDO", p.Numero, $"Estado: {p.Estado} → Completado");
    }

    public string? CancelarPedido(int id, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Pedidos.FindIndex(p => p.Id == id);
            if (i < 0) return "El pedido no existe.";
            var p = Pedidos[i];
            if (p.Estado is "Completado" or "Cancelado" or "En ruta") return "El pedido no puede cancelarse en su estado actual.";
            if (Entregas.Any(e => e.Pedido == p.Numero && e.Estado is "Programada" or "En ruta")) return "El pedido tiene una entrega programada.";
            foreach (var l in DetallePedidos.GetValueOrDefault(id) ?? []) Reservar(l.ProductoId, l.Cantidad, true);
            Pedidos[i] = p with { Estado = "Cancelado" };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Ventas, "UPDATE", "PEDIDO", p.Numero, $"Estado: {p.Estado} → Cancelado; reservas liberadas");
            return null;
        }
    }

    // ---------- Logística (LOG-001, LOG-003, LOG-004, LOG-006) ----------

    public IReadOnlyList<Pedido> PedidosPorDespachar() =>
        Pedidos.Where(p => p.TipoEntrega == "Domicilio" && p.Estado is not ("Cancelado" or "Completado")
                && !Entregas.Any(e => e.Pedido == p.Numero && e.Estado is not ("Entregada" or "Cancelada")))
            .OrderByDescending(p => p.Estado == "Listo para despacho").ThenBy(p => p.FechaAcordada).ToList();

    public IReadOnlyList<(Usuario Usuario, int Carga)> Repartidores(DateOnly fecha) =>
        Usuarios.Where(u => u.Activo && TienePermiso(u.Id, Permisos.LogMisEntregas))
            .Select(u => (u, Entregas.Count(e => e.Responsable == u.NombreUsuario && e.Fecha == fecha && e.Estado is "Programada" or "En ruta")))
            .OrderBy(x => x.Item2).ThenBy(x => x.u.NombreCompleto).ToList();

    public (Entrega? Entrega, string? Error) ProgramarEntrega(int pedidoId, DateOnly fecha, int responsableId, Usuario actor)
    {
        lock (_bloqueo)
        {
            var pedido = PedidosPorDespachar().FirstOrDefault(p => p.Id == pedidoId);
            if (pedido is null) return (null, "El pedido no está pendiente de despacho.");
            if (fecha < DateOnly.FromDateTime(DateTime.Today)) return (null, "La fecha programada no puede ser anterior a hoy.");
            var r = BuscarUsuario(responsableId);
            if (r is null || !r.Activo || !TienePermiso(r.Id, Permisos.LogMisEntregas)) return (null, "El responsable debe ser un repartidor activo.");

            var id = Entregas.Max(e => e.Id) + 1;
            var entrega = new Entrega(id, pedido.Numero, pedido.Cliente, pedido.Direccion ?? "Dirección por confirmar", fecha, r.NombreUsuario, r.NombreCompleto, "Programada", null);
            Entregas.Add(entrega);
            HistorialEntregas.Add(new(id, DateTime.Now, Quien(actor), "Programada", $"Programada para {Fmt.Fecha(fecha)}, asignada a {r.NombreCompleto}"));
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Logistica, "INSERT", "ENTREGA", id.ToString(), $"Entrega de {pedido.Numero} para {Fmt.Fecha(fecha)} con {r.NombreUsuario}");
            return (entrega, null);
        }
    }

    /// <summary>LOG-004 y LOG-006: cambia responsable y/o fecha. Devuelve el mensaje de éxito o un error.</summary>
    public (bool Ok, string Mensaje) ReprogramarEntrega(int entregaId, DateOnly fecha, int responsableId, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Entregas.FindIndex(e => e.Id == entregaId);
            if (i < 0) return (false, "La entrega no existe.");
            var e = Entregas[i];
            if (e.Estado is not ("Programada" or "Reprogramada" or "No entregada")) return (false, "Solo se reprograman entregas programadas o no realizadas.");
            if (fecha < DateOnly.FromDateTime(DateTime.Today)) return (false, "La nueva fecha no puede ser anterior a hoy.");
            var r = BuscarUsuario(responsableId);
            if (r is null || !r.Activo || !TienePermiso(r.Id, Permisos.LogMisEntregas)) return (false, "El responsable debe ser un repartidor activo.");

            var cambiaFecha = fecha != e.Fecha || e.Estado == "No entregada";
            var cambiaResp = r.NombreUsuario != e.Responsable;
            if (!cambiaFecha && !cambiaResp) return (false, "No hay cambios para guardar.");

            Entregas[i] = e with { Fecha = fecha, Responsable = r.NombreUsuario, ResponsableNombre = r.NombreCompleto, Estado = "Programada", Observacion = cambiaFecha ? null : e.Observacion };
            var detalle = new List<string>();
            if (cambiaFecha) detalle.Add($"Fecha: {Fmt.Fecha(e.Fecha)} → {Fmt.Fecha(fecha)}");
            if (cambiaResp) detalle.Add($"Responsable: {e.ResponsableNombre} → {r.NombreCompleto}");
            HistorialEntregas.Add(new(e.Id, DateTime.Now, Quien(actor), cambiaFecha ? "Reprogramada" : "Responsable asignado", string.Join("; ", detalle)));
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Logistica, "UPDATE", "ENTREGA", e.Id.ToString(), string.Join("; ", detalle));
            return (true, cambiaFecha ? "Entrega reprogramada" : "Responsable asignado");
        }
    }

    public string? ActualizarMiEntrega(int entregaId, string accion, string? observacion, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Entregas.FindIndex(e => e.Id == entregaId);
            // LOG-003: solo el responsable asignado puede actualizar su entrega.
            if (i < 0 || Entregas[i].Responsable != actor.NombreUsuario) return "La entrega no existe o no está asignada a usted.";
            var e = Entregas[i];
            var (desde, hacia) = accion switch
            {
                "ruta" => (new[] { "Programada", "Reprogramada" }, "En ruta"),
                "entregada" => (new[] { "En ruta" }, "Entregada"),
                "no-entregada" => (new[] { "En ruta" }, "No entregada"),
                _ => (Array.Empty<string>(), "")
            };
            if (!desde.Contains(e.Estado)) return "La entrega no puede pasar a ese estado.";
            if (hacia == "No entregada" && string.IsNullOrWhiteSpace(observacion)) return "Indique el motivo por el que no se entregó.";
            if (hacia == "Entregada" && !string.IsNullOrWhiteSpace(observacion)) observacion = $"Recibió: {observacion.Trim()}";

            Entregas[i] = e with { Estado = hacia, Observacion = string.IsNullOrWhiteSpace(observacion) ? e.Observacion : observacion.Trim() };
            HistorialEntregas.Add(new(e.Id, DateTime.Now, Quien(actor), hacia, observacion?.Trim() ?? ""));
            var pi = Pedidos.FindIndex(p => p.Numero == e.Pedido);
            if (pi >= 0)
            {
                if (hacia == "En ruta") Pedidos[pi] = Pedidos[pi] with { Estado = "En ruta" };
                else if (hacia == "Entregada") CompletarPedido(pi, actor);
                else if (hacia == "No entregada") Pedidos[pi] = Pedidos[pi] with { Estado = "Listo para despacho" };
            }
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Logistica, "UPDATE", "ENTREGA", e.Id.ToString(), $"Estado: {e.Estado} → {hacia}");
            return null;
        }
    }

    // ---------- Facturación ----------

    public static string ConsecutivoDe(Venta v) => $"0010000101{v.Id:0000000000}";

    public IReadOnlyList<Venta> VentasSinFactura() =>
        Ventas.Where(v => v.Estado == "Confirmada" && !Facturas.Any(f => f.Consecutivo == ConsecutivoDe(v)))
            .OrderByDescending(v => v.Fecha).ToList();

    public (Factura? Factura, string? Error) GenerarFactura(int ventaId, Usuario actor)
    {
        lock (_bloqueo)
        {
            var v = VentasSinFactura().FirstOrDefault(x => x.Id == ventaId);
            if (v is null) return (null, "La venta no existe, no está confirmada o ya tiene factura.");
            var credito = v.MetodoPago == "Crédito";
            var f = new Factura(Facturas.Max(x => x.Id) + 1, ConsecutivoDe(v), DateTime.Now, v.Cliente, credito ? "Crédito" : "Contado",
                v.Total, credito ? v.Total : 0, "Aceptada", credito ? DateOnly.FromDateTime(DateTime.Today.AddDays(30)) : null);
            Facturas.Add(f);
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Facturacion, "INSERT", "FACTURA", f.Consecutivo, $"Factura de {v.Numero} por {Fmt.Crc(v.Total)}; aceptada por Hacienda (simulado)");
            return (f, null);
        }
    }

    public string? RegistrarPago(PagoForm p, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Facturas.FindIndex(f => f.Id == p.FacturaId);
            if (i < 0) return "La factura no existe.";
            var f = Facturas[i];
            if (f.Saldo <= 0) return "La factura no tiene saldo pendiente.";
            if (p.Monto > f.Saldo) return $"El monto no puede ser mayor que el saldo ({Fmt.Crc(f.Saldo)}).";
            Facturas[i] = f with { Saldo = f.Saldo - p.Monto!.Value };
            Pagos.Add(new(Pagos.Count + 1, f.Id, DateTime.Now, p.Monto.Value, p.Metodo, p.Referencia?.Trim(), Quien(actor)));

            if (f.Condicion == "Crédito") AjustarSaldoCliente(f.Cliente, -p.Monto.Value);

            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Facturacion, "INSERT", "PAGO", f.Consecutivo, $"Pago de {Fmt.Crc(p.Monto.Value)} ({p.Metodo})");
            return null;
        }
    }

    private void AjustarSaldoCliente(string nombre, decimal monto)
    {
        var ci = Clientes.FindIndex(c => c.Nombre == nombre);
        if (ci >= 0) Clientes[ci] = Clientes[ci] with { SaldoPendiente = Math.Max(0, Clientes[ci].SaldoPendiente + monto) };
    }

    public string? LiquidarComision(string vendedor, string periodo, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = Comisiones.FindIndex(c => c.Vendedor == vendedor && c.Periodo == periodo);
            if (i < 0) return "La comisión no existe.";
            if (Comisiones[i].Estado != "Por liquidar") return "La comisión ya fue liquidada.";
            Comisiones[i] = Comisiones[i] with { Estado = "Liquidada" };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Facturacion, "UPDATE", "COMISION", $"{vendedor} · {periodo}", $"Liquidada por {Fmt.Crc(Comisiones[i].Monto)}");
            return null;
        }
    }

    public void GuardarReglasComision(IEnumerable<ReglaComisionItem> reglas, Usuario actor)
    {
        lock (_bloqueo)
        {
            foreach (var r in reglas)
                for (var i = 0; i < Comisiones.Count; i++)
                    if (Comisiones[i].Vendedor == r.Vendedor && Comisiones[i].Estado == "Por liquidar" && Comisiones[i].Porcentaje != r.Porcentaje)
                    {
                        AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Facturacion, "UPDATE", "REGLA_COMISION", r.Vendedor,
                            $"Porcentaje: {Comisiones[i].Porcentaje} % → {r.Porcentaje} %");
                        Comisiones[i] = Comisiones[i] with { Porcentaje = r.Porcentaje };
                    }
        }
    }

    // ---------- Agente de IA ----------

    public string? GuardarReglasAgente(ReglasAgenteForm f, Usuario actor)
    {
        lock (_bloqueo)
        {
            var i = FuncionesAgente.FindIndex(x => x.Codigo == f.Codigo);
            if (i < 0) return "La función no existe.";
            ReglasAgente[f.Codigo] = (f.Reglas.Trim(), f.Ejemplos?.Trim());
            // Un cambio de reglas crea una versión nueva que debe validarse antes de ejecutarse.
            FuncionesAgente[i] = FuncionesAgente[i] with { Version = FuncionesAgente[i].Version + 1, Estado = "No validada", ProximaEjecucion = null, IntervaloMinutos = f.IntervaloMinutos };
            AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Core, "UPDATE", "FUNCION_AGENTE", f.Codigo, $"Versión {FuncionesAgente[i].Version} creada; pendiente de validar");
            return null;
        }
    }

    public int ValidarVersiones(Usuario actor)
    {
        lock (_bloqueo)
        {
            var n = 0;
            for (var i = 0; i < FuncionesAgente.Count; i++)
            {
                var f = FuncionesAgente[i];
                if (f.Estado != "No validada") continue;
                FuncionesAgente[i] = f with { Estado = "Validada", ProximaEjecucion = DateTime.Now.AddMinutes(f.IntervaloMinutos), UltimoResultado = "Pendiente" };
                AnotarBitacora(actor.Id, Quien(actor), ModuloBitacora.Core, "UPDATE", "FUNCION_AGENTE", f.Codigo, $"Versión {f.Version} validada y programada");
                n++;
            }
            return n;
        }
    }
}
