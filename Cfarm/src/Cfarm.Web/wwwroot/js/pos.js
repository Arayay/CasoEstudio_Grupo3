// Punto de venta (prototipo). El navegador calcula los importes solo como ayuda visual;
// el servidor vuelve a validar productos, existencias y precios antes de registrar la venta.
(function () {
    "use strict";

    const productos = JSON.parse(document.getElementById("datos-productos").textContent);
    const clientes = JSON.parse(document.getElementById("datos-clientes").textContent);
    const IMPUESTO = 0.13;

    const contenedor = document.getElementById("productos-pos");
    const buscador = document.getElementById("buscar-producto");
    const cuerpo = document.getElementById("lineas-venta");
    const selCliente = document.getElementById("clienteId");
    const notaCliente = document.getElementById("nota-cliente");
    const selPago = document.getElementById("metodoPago");
    const btnConfirmar = document.getElementById("confirmar");
    const campoLineas = document.getElementById("lineas");
    const form = document.getElementById("form-venta");

    const formato = new Intl.NumberFormat("es-CR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const crc = (v) => "₡" + formato.format(v);

    /** @type {Map<number, number>} id de producto → cantidad */
    const carrito = new Map();

    function escapar(texto) {
        const div = document.createElement("div");
        div.textContent = texto;
        return div.innerHTML;
    }

    function pintarProductos() {
        const filtro = buscador.value.trim().toLowerCase();
        contenedor.innerHTML = "";
        productos
            .filter((p) => !filtro || p.codigo.toLowerCase().includes(filtro) || p.nombre.toLowerCase().includes(filtro))
            .forEach((p) => {
                const restante = p.disponible - (carrito.get(p.id) || 0);
                const b = document.createElement("button");
                b.type = "button";
                b.className = "producto-pos";
                b.disabled = restante <= 0;
                b.setAttribute("aria-label", `Agregar ${p.nombre}, ${crc(p.precio)}, ${restante} disponibles`);
                b.innerHTML =
                    `<span class="codigo">${escapar(p.codigo)} · ${escapar(p.categoria)}</span>` +
                    `<span class="nombre">${escapar(p.nombre)}</span>` +
                    `<span class="disp">${restante > 0 ? restante + " disponibles" : "Sin disponibilidad"}</span>` +
                    `<span class="precio">${crc(p.precio)}</span>`;
                b.addEventListener("click", () => agregar(p.id));
                contenedor.appendChild(b);
            });
        if (!contenedor.children.length) {
            contenedor.innerHTML = '<p class="texto-suave">No hay productos que coincidan.</p>';
        }
    }

    function agregar(id) {
        const p = productos.find((x) => x.id === id);
        const actual = carrito.get(id) || 0;
        if (actual < p.disponible) carrito.set(id, actual + 1);
        actualizar();
    }

    function cambiarCantidad(id, valor) {
        const p = productos.find((x) => x.id === id);
        let cantidad = parseInt(valor, 10);
        if (isNaN(cantidad) || cantidad < 1) cantidad = 1;
        if (cantidad > p.disponible) cantidad = p.disponible;
        carrito.set(id, cantidad);
        actualizar();
    }

    function quitar(id) {
        carrito.delete(id);
        actualizar();
    }

    function descuentoCliente() {
        const c = clientes.find((x) => String(x.id) === selCliente.value);
        return c && c.tipo === "Mayorista" ? c.descuento : 0;
    }

    function actualizar() {
        cuerpo.innerHTML = "";
        let subtotal = 0;

        carrito.forEach((cantidad, id) => {
            const p = productos.find((x) => x.id === id);
            const importe = p.precio * cantidad;
            subtotal += importe;

            const fila = document.createElement("tr");
            fila.innerHTML =
                `<td>${escapar(p.nombre)}<div class="texto-suave" style="font-size:12px">${crc(p.precio)} c/u</div></td>` +
                `<td class="num"><input type="number" class="cantidad" min="1" max="${p.disponible}" step="1" value="${cantidad}" aria-label="Cantidad de ${escapar(p.nombre)}"></td>` +
                `<td class="num">${crc(importe)}</td>` +
                `<td><button type="button" class="btn-icono" aria-label="Quitar ${escapar(p.nombre)}" title="Quitar"><svg class="icono" width="18" height="18" aria-hidden="true"><use href="#i-trash"></use></svg></button></td>`;
            fila.querySelector("input").addEventListener("change", (e) => cambiarCantidad(id, e.target.value));
            fila.querySelector("button").addEventListener("click", () => quitar(id));
            cuerpo.appendChild(fila);
        });

        if (carrito.size === 0) {
            cuerpo.innerHTML = '<tr><td colspan="4" class="tabla-vacia">Seleccione productos de la lista.</td></tr>';
        }

        const porcentaje = descuentoCliente();
        const descuento = subtotal * porcentaje / 100;
        const base = subtotal - descuento;
        const impuesto = base * IMPUESTO;

        document.getElementById("subtotal").textContent = crc(subtotal);
        document.getElementById("descuento").textContent = porcentaje ? `− ${crc(descuento)} (${porcentaje} %)` : crc(0);
        document.getElementById("impuesto").textContent = crc(impuesto);
        document.getElementById("total").textContent = crc(base + impuesto);

        notaCliente.textContent = porcentaje ? `Se aplica la lista de precios de mayorista (${porcentaje} % sobre precio de detalle).` : "";
        campoLineas.value = JSON.stringify([...carrito].map(([id, cantidad]) => ({ id, cantidad })));

        // VEN-013: en efectivo se pide el monto recibido y se muestra el vuelto al digitarlo.
        const total = Math.round((base + impuesto) * 100) / 100;
        const efectivo = selPago.value === "Efectivo";
        cajaVuelto.hidden = !efectivo;
        montoRecibido.required = efectivo;
        cajaVuelto.setAttribute("data-total", String(total));
        cajaVuelto.dispatchEvent(new Event("total-cambiado"));
        const recibido = parseFloat(montoRecibido.value);
        const faltaEfectivo = efectivo && (isNaN(recibido) || recibido < total);

        btnConfirmar.disabled = carrito.size === 0 || !selPago.value || faltaEfectivo;
        pintarProductos();
    }

    const cajaVuelto = document.getElementById("caja-vuelto");
    const montoRecibido = document.getElementById("montoRecibido");
    montoRecibido.addEventListener("input", actualizar);

    buscador.addEventListener("input", pintarProductos);
    selCliente.addEventListener("change", actualizar);
    selPago.addEventListener("change", actualizar);
    form.addEventListener("submit", (e) => {
        if (carrito.size === 0 || !selPago.value || btnConfirmar.disabled) e.preventDefault();
    });

    actualizar();
})();
