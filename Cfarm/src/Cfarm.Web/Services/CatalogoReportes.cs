using Cfarm.Web.Infrastructure;
using Cfarm.Web.Models;

namespace Cfarm.Web.Services;

/// <summary>
/// Catálogo de reportes (REP-001 a REP-005 y consultas complementarias). Cada reporte lee sus filtros
/// de la cadena de consulta, valida y arma un <see cref="ReporteVM"/> que se usa igual en pantalla y al exportar.
/// Las consultas solo leen: no modifican ningún registro.
/// </summary>
public class CatalogoReportes(DatosDemo datos)
{
    public static readonly DefinicionReporte[] Definiciones =
    [
        new("ventas", "Ventas por período, cliente y vendedor", "REP-001",
            "Ventas registradas en un período, con filtro opcional por cliente y vendedor.", [Permisos.RepConsultas]),
        new("indicadores", "Indicadores de ventas", "REP-002",
            "Cantidad de ventas, importe acumulado y ticket promedio por moneda y estado.", [Permisos.RepIndicadores]),
        new("movimientos", "Movimientos de un producto", "REP-003",
            "Entradas y salidas de un producto en un período, en orden cronológico.", [Permisos.RepMovimientos]),
        new("saldos", "Saldos pendientes por cliente", "REP-004",
            "Documentos con saldo pendiente de un cliente y el total por moneda.", [Permisos.RepConsultas]),
        new("seguimiento", "Seguimiento de entregas", "REP-005",
            "Estado actual de una entrega y la secuencia de cambios registrados.", [Permisos.RepSeguimiento]),
        new("compras", "Compras por proveedor", "Complementario",
            "Órdenes de compra agrupadas por proveedor en un período.", [Permisos.RepConsultas]),
        new("existencias", "Existencias por categoría", "Complementario",
            "Existencia física, reservada y disponible por producto, agrupada por categoría.", [Permisos.RepConsultas]),
        new("produccion", "Producción y cosechas por especie", "Complementario",
            "Plantas sembradas, pérdidas, cosechadas e ingresadas al inventario por especie.", [Permisos.RepConsultas]),
        new("comisiones", "Comisiones por vendedor", "Complementario",
            "Ventas pagadas, porcentaje y monto de comisión por vendedor y período.", [Permisos.RepConsultas]),
        new("pedidos", "Pedidos y reservas por estado", "Complementario",
            "Pedidos del período por estado y tipo de entrega, con el total reservado en bodega.", [Permisos.RepConsultas])
    ];

    public static DefinicionReporte? Buscar(string? clave) =>
        Definiciones.FirstOrDefault(d => string.Equals(d.Clave, clave, StringComparison.OrdinalIgnoreCase));

    public static bool PuedeVer(DefinicionReporte def, SesionActual sesion) => sesion.PuedeAlguno(def.Permisos);

    public ReporteVM Generar(DefinicionReporte def, IQueryCollection q, SesionActual sesion)
    {
        var vm = new ReporteVM { Definicion = def, GeneradoPor = sesion.Usuario?.NombreCompleto };
        switch (def.Clave)
        {
            case "ventas": Ventas(vm, q); break;
            case "indicadores": Indicadores(vm, q); break;
            case "movimientos": Movimientos(vm, q); break;
            case "saldos": Saldos(vm, q); break;
            case "seguimiento": Seguimiento(vm, q, sesion); break;
            case "compras": Compras(vm, q); break;
            case "existencias": Existencias(vm, q); break;
            case "produccion": Produccion(vm, q); break;
            case "comisiones": Comisiones(vm, q); break;
            case "pedidos": Pedidos(vm, q); break;
        }
        return vm;
    }

    // ───────────────────────── utilidades de filtros ─────────────────────────

    private static string? Leer(IQueryCollection q, string nombre)
    {
        var v = q[nombre].ToString().Trim();
        return v.Length == 0 ? null : v;
    }

    /// <summary>Período obligatorio. Si no viene, usa los últimos 30 días para que el reporte abra con datos.</summary>
    private static (DateOnly Desde, DateOnly Hasta)? Periodo(ReporteVM vm, IQueryCollection q, int diasAtras = 30)
    {
        var primeraVez = !q.ContainsKey("desde") && !q.ContainsKey("hasta");
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var textoDesde = primeraVez ? hoy.AddDays(-diasAtras).ToString("yyyy-MM-dd") : Leer(q, "desde");
        var textoHasta = primeraVez ? hoy.ToString("yyyy-MM-dd") : Leer(q, "hasta");
        vm.Filtros.Add(new("desde", "Fecha inicial", "date", textoDesde, true));
        vm.Filtros.Add(new("hasta", "Fecha final", "date", textoHasta, true));

        DateOnly desde = default, hasta = default;
        if (textoDesde is null) vm.Errores.Add("Ingrese la fecha inicial.");
        else if (!DateOnly.TryParse(textoDesde, out desde)) vm.Errores.Add("La fecha inicial no tiene un formato válido.");
        if (textoHasta is null) vm.Errores.Add("Ingrese la fecha final.");
        else if (!DateOnly.TryParse(textoHasta, out hasta)) vm.Errores.Add("La fecha final no tiene un formato válido.");
        if (vm.Errores.Count > 0) return null;
        if (desde > hasta) { vm.Errores.Add("La fecha inicial no puede ser posterior a la fecha final."); return null; }
        vm.Subtitulo = $"Período del {Fmt.Fecha(desde)} al {Fmt.Fecha(hasta)}";
        return (desde, hasta);
    }

    /// <summary>Incluye desde el inicio de la fecha inicial hasta antes del inicio del día siguiente a la final.</summary>
    private static bool EnPeriodo(DateTime fecha, (DateOnly Desde, DateOnly Hasta) p) =>
        fecha >= p.Desde.ToDateTime(TimeOnly.MinValue) && fecha < p.Hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);

    private static bool EnPeriodo(DateOnly fecha, (DateOnly Desde, DateOnly Hasta) p) => fecha >= p.Desde && fecha <= p.Hasta;

    /// <summary>Filtro de lista. Valida que el valor elegido exista entre las opciones.</summary>
    private static string? Opcion(ReporteVM vm, IQueryCollection q, string nombre, string etiqueta,
        IEnumerable<OpcionFiltro> opciones, bool obligatorio = false, string? porDefecto = null, string? textoTodos = "Todos")
    {
        var lista = opciones.ToList();
        var valor = q.ContainsKey(nombre) ? Leer(q, nombre) : porDefecto;
        vm.Filtros.Add(new(nombre, etiqueta, "select", valor, obligatorio, lista, obligatorio ? null : textoTodos));
        if (valor is null)
        {
            if (obligatorio) vm.Errores.Add($"Seleccione {etiqueta.ToLowerInvariant()}.");
            return null;
        }
        if (!lista.Any(o => o.Valor == valor)) { vm.Errores.Add($"{etiqueta} seleccionado no existe."); return null; }
        return valor;
    }

    private static IEnumerable<OpcionFiltro> Textos(IEnumerable<string> valores) =>
        valores.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().Order().Select(v => new OpcionFiltro(v, v));

    // ───────────────────────── REP-001 ─────────────────────────

    private void Ventas(ReporteVM vm, IQueryCollection q)
    {
        const string sinCliente = "Sin cliente asociado", sinVendedor = "Sin vendedor asociado";
        var periodo = Periodo(vm, q);
        var cliente = Opcion(vm, q, "cliente", "Cliente", Textos(datos.Clientes.Select(c => c.Nombre).Concat(datos.Ventas.Select(v => v.Cliente))));
        var vendedor = Opcion(vm, q, "vendedor", "Vendedor", Textos(datos.Ventas.Select(v => v.Vendedor)));
        vm.Columnas = [new("Venta"), new("Fecha", TipoColumna.FechaHora), new("Cliente"), new("Vendedor"), new("Canal"),
            new("Método de pago"), new("Estado"), new("Total", TipoColumna.Moneda)];
        vm.MensajeVacio = "No existen ventas que coincidan con los filtros seleccionados.";
        if (periodo is null || !vm.Valido) return;

        var ventas = datos.Ventas
            .Where(v => EnPeriodo(v.Fecha, periodo.Value))
            .Where(v => cliente is null || v.Cliente == cliente)
            .Where(v => vendedor is null || v.Vendedor == vendedor)
            .OrderBy(v => v.Fecha).ThenBy(v => v.Id).ToList();
        foreach (var v in ventas)
            vm.Filas.Add([v.Numero, v.Fecha, string.IsNullOrWhiteSpace(v.Cliente) ? sinCliente : v.Cliente,
                string.IsNullOrWhiteSpace(v.Vendedor) ? sinVendedor : v.Vendedor, v.Canal, v.MetodoPago, v.Estado, v.Total]);

        var validas = ventas.Where(v => v.Estado != "Anulada").ToList();
        vm.Totales = ["Total (sin anuladas)", null, null, null, null, null, null, validas.Sum(v => v.Total)];
        vm.Resumen.Add(("Ventas encontradas", Fmt.Entero(ventas.Count)));
        vm.Resumen.Add(("Importe sin anuladas", Fmt.Crc(validas.Sum(v => v.Total))));
        vm.Resumen.Add(("Anuladas", Fmt.Entero(ventas.Count - validas.Count)));
    }

    // ───────────────────────── REP-002 ─────────────────────────

    private void Indicadores(ReporteVM vm, IQueryCollection q)
    {
        var periodo = Periodo(vm, q);
        vm.Columnas = [new("Moneda"), new("Estado"), new("Cantidad de ventas", TipoColumna.Entero),
            new("Importe acumulado", TipoColumna.Moneda), new("Ticket promedio", TipoColumna.Moneda)];
        vm.MensajeExito = "Indicadores calculados correctamente.";
        vm.MensajeVacio = "El período seleccionado no tiene ventas registradas.";
        if (periodo is null) return;

        var grupos = datos.Ventas.Where(v => EnPeriodo(v.Fecha, periodo.Value))
            .GroupBy(v => (Moneda: "CRC", v.Estado))
            .OrderBy(g => g.Key.Moneda).ThenBy(g => g.Key.Estado);
        foreach (var g in grupos)
        {
            var cantidad = g.Count();
            var importe = g.Sum(v => v.Total);
            vm.Filas.Add([g.Key.Moneda, g.Key.Estado, cantidad, importe, Math.Round(importe / cantidad, 2)]);
        }
        var confirmadas = datos.Ventas.Where(v => EnPeriodo(v.Fecha, periodo.Value) && v.Estado == "Confirmada").ToList();
        vm.Resumen.Add(("Ventas confirmadas", Fmt.Entero(confirmadas.Count)));
        vm.Resumen.Add(("Importe confirmado", Fmt.Crc(confirmadas.Sum(v => v.Total))));
        vm.Resumen.Add(("Ticket promedio", Fmt.Crc(confirmadas.Count == 0 ? 0 : Math.Round(confirmadas.Sum(v => v.Total) / confirmadas.Count, 2))));
    }

    // ───────────────────────── REP-003 ─────────────────────────

    private void Movimientos(ReporteVM vm, IQueryCollection q)
    {
        var productos = datos.Productos.OrderBy(p => p.Codigo).ToList();
        var opciones = productos.Select(p => new OpcionFiltro(p.Id.ToString(), $"{p.Codigo} · {p.Nombre}"));
        var conMovimientos = datos.Movimientos.Select(m => m.ProductoId).FirstOrDefault();
        var valor = Opcion(vm, q, "producto", "Producto", opciones, obligatorio: true,
            porDefecto: (conMovimientos == 0 ? productos.First().Id : conMovimientos).ToString());
        var periodo = Periodo(vm, q, 60);
        vm.Columnas = [new("Fecha y hora", TipoColumna.FechaHora), new("Tipo de movimiento"), new("Cantidad", TipoColumna.Entero),
            new("Unidad"), new("Ubicación"), new("Referencia"), new("Usuario")];
        vm.MensajeExito = "Movimientos consultados correctamente.";
        vm.MensajeVacio = "El producto no tiene movimientos en el período.";
        if (periodo is null || valor is null) return;

        var producto = productos.First(p => p.Id.ToString() == valor);
        var movimientos = datos.Movimientos.Where(m => m.ProductoId == producto.Id && EnPeriodo(m.Fecha, periodo.Value))
            .OrderBy(m => m.Fecha).ToList();
        foreach (var m in movimientos)
            vm.Filas.Add([m.Fecha, m.Tipo, m.Cantidad, "unid.", m.Ubicacion, m.Referencia, m.Usuario]);
        vm.Resumen.Add(("Producto", $"{producto.Codigo} · {producto.Nombre}"));
        vm.Resumen.Add(("Entradas", "+" + Fmt.Entero(movimientos.Where(m => m.Cantidad > 0).Sum(m => m.Cantidad))));
        vm.Resumen.Add(("Salidas", "−" + Fmt.Entero(-movimientos.Where(m => m.Cantidad < 0).Sum(m => m.Cantidad))));
    }

    // ───────────────────────── REP-004 ─────────────────────────

    private void Saldos(ReporteVM vm, IQueryCollection q)
    {
        var clientes = datos.Clientes.OrderBy(c => c.Nombre).ToList();
        var conSaldo = datos.Facturas.FirstOrDefault(f => f.Saldo > 0)?.Cliente;
        var porDefecto = clientes.FirstOrDefault(c => c.Nombre == conSaldo) ?? clientes.First();
        var valor = Opcion(vm, q, "cliente", "Cliente", clientes.Select(c => new OpcionFiltro(c.Id.ToString(), c.Nombre)),
            obligatorio: true, porDefecto: porDefecto.Id.ToString());
        vm.Columnas = [new("Documento"), new("Emisión", TipoColumna.Fecha), new("Vencimiento", TipoColumna.Fecha), new("Moneda"),
            new("Monto original", TipoColumna.Moneda), new("Pagos aplicados", TipoColumna.Moneda), new("Saldo pendiente", TipoColumna.Moneda)];
        vm.MensajeExito = "Saldos consultados correctamente.";
        vm.MensajeVacio = "El cliente no tiene cuentas por cobrar pendientes.";
        if (valor is null) return;

        var cliente = clientes.First(c => c.Id.ToString() == valor);
        vm.Subtitulo = $"Cliente: {cliente.Nombre} · Cédula {cliente.Cedula}";
        var facturas = datos.Facturas.Where(f => f.Cliente == cliente.Nombre && f.Saldo > 0 && f.EstadoHacienda != "Anulada")
            .OrderBy(f => f.Vencimiento ?? DateOnly.FromDateTime(f.Fecha)).ToList();
        foreach (var f in facturas)
        {
            var aplicado = datos.Pagos.Where(p => p.FacturaId == f.Id).Sum(p => p.Monto);
            vm.Filas.Add([f.Consecutivo, f.Fecha, f.Vencimiento, "CRC", f.Total, aplicado, f.Saldo]);
        }
        vm.Totales = ["Total CRC", null, null, null, facturas.Sum(f => f.Total), null, facturas.Sum(f => f.Saldo)];
        vm.Resumen.Add(("Documentos pendientes", Fmt.Entero(facturas.Count)));
        vm.Resumen.Add(("Total pendiente (CRC)", Fmt.Crc(facturas.Sum(f => f.Saldo))));
        vm.Resumen.Add(("Límite de crédito", Fmt.Crc(cliente.LimiteCredito)));
    }

    // ───────────────────────── REP-005 ─────────────────────────

    private void Seguimiento(ReporteVM vm, IQueryCollection q, SesionActual sesion)
    {
        // El mensajero solo ve sus entregas; el usuario sale de la sesión, no de un campo editable.
        var veTodas = sesion.PuedeAlguno(Permisos.RepConsultas, Permisos.LogEntregas, Permisos.LogProgramar);
        var usuario = sesion.Usuario?.NombreUsuario;
        var visibles = datos.Entregas.Where(e => veTodas || e.Responsable == usuario).OrderBy(e => e.Id).ToList();
        var valor = Opcion(vm, q, "entrega", "Entrega",
            visibles.Select(e => new OpcionFiltro(e.Id.ToString(), $"#{e.Id} · {e.Pedido} · {e.Cliente}")), textoTodos: "Todas mis entregas");
        vm.MensajeExito = "Seguimiento consultado correctamente.";

        if (q.ContainsKey("entrega") && valor is null && Leer(q, "entrega") is not null)
        {
            vm.Errores.Clear();
            vm.Errores.Add("La entrega no existe o no tiene permiso para consultarla.");
            return;
        }
        if (valor is null)
        {
            vm.Subtitulo = veTodas ? "Todas las entregas" : $"Entregas asignadas a {sesion.Usuario?.NombreCompleto}";
            vm.Columnas = [new("Entrega", TipoColumna.Entero), new("Pedido"), new("Cliente"), new("Fecha", TipoColumna.Fecha),
                new("Responsable"), new("Estado actual"), new("Último cambio", TipoColumna.FechaHora)];
            vm.MensajeVacio = "No hay entregas para consultar.";
            foreach (var e in visibles)
            {
                var ultimo = datos.HistorialEntregas.Where(h => h.EntregaId == e.Id).OrderBy(h => h.Fecha).LastOrDefault();
                vm.Filas.Add([e.Id, e.Pedido, e.Cliente, e.Fecha, e.ResponsableNombre, e.Estado, ultimo?.Fecha]);
            }
            foreach (var g in visibles.GroupBy(e => e.Estado).OrderBy(g => g.Key))
                vm.Resumen.Add((g.Key, Fmt.Entero(g.Count())));
            return;
        }

        var entrega = visibles.First(e => e.Id.ToString() == valor);
        vm.Subtitulo = $"Entrega #{entrega.Id} · Pedido {entrega.Pedido} · {entrega.Cliente}";
        vm.Resumen.Add(("Responsable", entrega.ResponsableNombre));
        vm.Resumen.Add(("Estado actual", entrega.Estado));
        vm.Resumen.Add(("Fecha programada", Fmt.Fecha(entrega.Fecha)));
        vm.Columnas = [new("Fecha del cambio", TipoColumna.FechaHora), new("Estado"), new("Usuario"), new("Observación")];
        vm.MensajeVacio = "La entrega no tiene cambios registrados.";
        foreach (var h in datos.HistorialEntregas.Where(h => h.EntregaId == entrega.Id).OrderBy(h => h.Fecha))
            vm.Filas.Add([h.Fecha, h.Estado, h.Usuario, h.Detalle]);
    }

    // ───────────────────────── complementarios ─────────────────────────

    private void Compras(ReporteVM vm, IQueryCollection q)
    {
        var periodo = Periodo(vm, q, 60);
        var proveedor = Opcion(vm, q, "proveedor", "Proveedor", Textos(datos.OrdenesCompra.Select(o => o.Proveedor)));
        var estado = Opcion(vm, q, "estado", "Estado", Textos(datos.OrdenesCompra.Select(o => o.Estado)));
        vm.Columnas = [new("Proveedor"), new("Órdenes", TipoColumna.Entero), new("Líneas", TipoColumna.Entero),
            new("Recibidas", TipoColumna.Entero), new("Pendientes", TipoColumna.Entero), new("Total comprado", TipoColumna.Moneda)];
        vm.MensajeVacio = "No hay órdenes de compra en el período.";
        if (periodo is null || !vm.Valido) return;

        var ordenes = datos.OrdenesCompra.Where(o => EnPeriodo(o.Fecha, periodo.Value))
            .Where(o => proveedor is null || o.Proveedor == proveedor)
            .Where(o => estado is null || o.Estado == estado).ToList();
        foreach (var g in ordenes.GroupBy(o => o.Proveedor).OrderByDescending(g => g.Sum(o => o.Total)))
            vm.Filas.Add([g.Key, g.Count(), g.Sum(o => o.Lineas), g.Count(o => o.Estado == "Recibida"),
                g.Count(o => o.Estado is not ("Recibida" or "Cancelada")), g.Sum(o => o.Total)]);
        vm.Totales = ["Total", ordenes.Count, ordenes.Sum(o => o.Lineas), ordenes.Count(o => o.Estado == "Recibida"),
            ordenes.Count(o => o.Estado is not ("Recibida" or "Cancelada")), ordenes.Sum(o => o.Total)];
        vm.Resumen.Add(("Proveedores", Fmt.Entero(vm.Filas.Count)));
        vm.Resumen.Add(("Órdenes", Fmt.Entero(ordenes.Count)));
        vm.Resumen.Add(("Total comprado", Fmt.Crc(ordenes.Sum(o => o.Total))));
    }

    private void Existencias(ReporteVM vm, IQueryCollection q)
    {
        var categoria = Opcion(vm, q, "categoria", "Categoría", Textos(datos.Productos.Select(p => p.Categoria)), textoTodos: "Todas");
        var ubicacion = Opcion(vm, q, "ubicacion", "Ubicación", Textos(datos.Existencias.Select(e => e.Ubicacion)), textoTodos: "Todas");
        vm.Columnas = [new("Categoría"), new("Código"), new("Producto"), new("Ubicación"), new("Física", TipoColumna.Entero),
            new("Reservada", TipoColumna.Entero), new("Disponible", TipoColumna.Entero), new("Costo unitario", TipoColumna.Moneda),
            new("Valor del inventario", TipoColumna.Moneda)];
        vm.Subtitulo = $"Corte al {Fmt.FechaHora(DateTime.Now)}";
        if (!vm.Valido) return;

        var filas = (from e in datos.Existencias
                     join p in datos.Productos on e.ProductoId equals p.Id
                     where p.Activo && (categoria is null || p.Categoria == categoria) && (ubicacion is null || e.Ubicacion == ubicacion)
                     orderby p.Categoria, p.Codigo, e.Ubicacion
                     select (p, e)).ToList();
        foreach (var (p, e) in filas)
            vm.Filas.Add([p.Categoria, p.Codigo, p.Nombre, e.Ubicacion, e.Fisica, e.Reservada, e.Disponible, p.CostoUnitario, e.Fisica * p.CostoUnitario]);
        vm.Totales = ["Total", null, null, null, filas.Sum(x => x.e.Fisica), filas.Sum(x => x.e.Reservada),
            filas.Sum(x => x.e.Disponible), null, filas.Sum(x => x.e.Fisica * x.p.CostoUnitario)];
        foreach (var g in filas.GroupBy(x => x.p.Categoria))
            vm.Resumen.Add((g.Key, Fmt.Entero(g.Sum(x => x.e.Disponible)) + " disp."));
    }

    private void Produccion(ReporteVM vm, IQueryCollection q)
    {
        var periodo = Periodo(vm, q, 365);
        var especie = Opcion(vm, q, "especie", "Especie", Textos(datos.Cultivos.Select(c => c.Especie)), textoTodos: "Todas");
        vm.Columnas = [new("Especie"), new("Cultivos", TipoColumna.Entero), new("Plantadas", TipoColumna.Entero),
            new("Pérdidas", TipoColumna.Entero), new("% pérdida", TipoColumna.Porcentaje), new("Cosechadas", TipoColumna.Entero),
            new("Ingresadas al inventario", TipoColumna.Entero), new("Pendientes de ingreso", TipoColumna.Entero)];
        vm.MensajeVacio = "No hay cultivos iniciados en el período.";
        if (periodo is null || !vm.Valido) return;

        var cultivos = datos.Cultivos.Where(c => EnPeriodo(c.FechaInicio, periodo.Value))
            .Where(c => especie is null || c.Especie == especie).ToList();
        foreach (var g in cultivos.GroupBy(c => c.Especie).OrderBy(g => g.Key))
        {
            var plantadas = g.Sum(c => c.CantidadPlantada);
            var perdidas = g.Sum(c => c.Perdidas);
            vm.Filas.Add([g.Key, g.Count(), plantadas, perdidas, plantadas == 0 ? 0m : Math.Round(perdidas * 100m / plantadas, 2),
                g.Sum(c => c.Cosechadas), g.Sum(c => c.Ingresadas), g.Sum(c => c.PendientesDeIngreso)]);
        }
        var tp = cultivos.Sum(c => c.CantidadPlantada);
        var tl = cultivos.Sum(c => c.Perdidas);
        vm.Totales = ["Total", cultivos.Count, tp, tl, tp == 0 ? 0m : Math.Round(tl * 100m / tp, 2),
            cultivos.Sum(c => c.Cosechadas), cultivos.Sum(c => c.Ingresadas), cultivos.Sum(c => c.PendientesDeIngreso)];
        vm.Resumen.Add(("Cultivos", Fmt.Entero(cultivos.Count)));
        vm.Resumen.Add(("Cosechadas", Fmt.Entero(cultivos.Sum(c => c.Cosechadas))));
        vm.Resumen.Add(("En proceso", Fmt.Entero(cultivos.Count(c => c.Estado == "En proceso"))));
    }

    private void Comisiones(ReporteVM vm, IQueryCollection q)
    {
        var periodo = Opcion(vm, q, "periodo", "Período", Textos(datos.Comisiones.Select(c => c.Periodo)));
        var vendedor = Opcion(vm, q, "vendedor", "Vendedor", Textos(datos.Comisiones.Select(c => c.Vendedor)));
        var estado = Opcion(vm, q, "estado", "Estado", Textos(datos.Comisiones.Select(c => c.Estado)));
        vm.Columnas = [new("Vendedor"), new("Período"), new("Ventas pagadas", TipoColumna.Moneda),
            new("Porcentaje", TipoColumna.Porcentaje), new("Comisión", TipoColumna.Moneda), new("Estado")];
        vm.MensajeVacio = "No hay comisiones con esos filtros.";
        if (!vm.Valido) return;

        var lista = datos.Comisiones.Where(c => periodo is null || c.Periodo == periodo)
            .Where(c => vendedor is null || c.Vendedor == vendedor)
            .Where(c => estado is null || c.Estado == estado)
            .OrderBy(c => c.Vendedor).ThenBy(c => c.Periodo).ToList();
        foreach (var c in lista)
            vm.Filas.Add([c.Vendedor, c.Periodo, c.VentasPagadas, c.Porcentaje, c.Monto, c.Estado]);
        vm.Totales = ["Total", null, lista.Sum(c => c.VentasPagadas), null, lista.Sum(c => c.Monto), null];
        vm.Resumen.Add(("Por liquidar", Fmt.Crc(lista.Where(c => c.Estado != "Liquidada").Sum(c => c.Monto))));
        vm.Resumen.Add(("Liquidadas", Fmt.Crc(lista.Where(c => c.Estado == "Liquidada").Sum(c => c.Monto))));
    }

    private void Pedidos(ReporteVM vm, IQueryCollection q)
    {
        var periodo = Periodo(vm, q);
        var estado = Opcion(vm, q, "estado", "Estado", Textos(datos.Pedidos.Select(p => p.Estado)));
        var tipo = Opcion(vm, q, "tipo", "Tipo de entrega", Textos(datos.Pedidos.Select(p => p.TipoEntrega)));
        vm.Columnas = [new("Pedido"), new("Fecha", TipoColumna.FechaHora), new("Cliente"), new("Origen"), new("Tipo de entrega"),
            new("Fecha acordada", TipoColumna.Fecha), new("Estado"), new("Total", TipoColumna.Moneda)];
        vm.MensajeVacio = "No hay pedidos en el período con esos filtros.";
        if (periodo is null || !vm.Valido) return;

        var pedidos = datos.Pedidos.Where(p => EnPeriodo(p.Fecha, periodo.Value))
            .Where(p => estado is null || p.Estado == estado)
            .Where(p => tipo is null || p.TipoEntrega == tipo)
            .OrderBy(p => p.Estado).ThenBy(p => p.Fecha).ToList();
        foreach (var p in pedidos)
            vm.Filas.Add([p.Numero, p.Fecha, p.Cliente, p.Origen, p.TipoEntrega, p.FechaAcordada, p.Estado, p.Total]);
        vm.Totales = ["Total", null, null, null, null, null, null, pedidos.Sum(p => p.Total)];
        foreach (var g in pedidos.GroupBy(p => p.Estado).OrderBy(g => g.Key))
            vm.Resumen.Add((g.Key, $"{g.Count()} · {Fmt.Crc(g.Sum(p => p.Total))}"));
        vm.Resumen.Add(("Unidades reservadas en bodega", Fmt.Entero(datos.Existencias.Sum(e => e.Reservada))));
    }
}
