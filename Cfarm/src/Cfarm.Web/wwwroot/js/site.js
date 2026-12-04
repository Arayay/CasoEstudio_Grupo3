// Cfarm · Interacciones del navegador (DN01 4.3: confirmaciones, filtros, campos incompletos).
// Las validaciones del navegador solo ayudan al usuario; el servidor vuelve a comprobar todo.
(function () {
    "use strict";

    // Menú lateral en pantallas pequeñas
    const botonMenu = document.querySelector('[data-accion="menu"]');
    const velo = document.querySelector('[data-accion="cerrar-menu"]');

    function alternarMenu(abrir) {
        document.body.classList.toggle("menu-abierto", abrir);
        if (botonMenu) botonMenu.setAttribute("aria-expanded", String(abrir));
        if (velo) velo.hidden = !abrir;
    }

    if (botonMenu) {
        botonMenu.addEventListener("click", () =>
            alternarMenu(!document.body.classList.contains("menu-abierto")));
    }
    if (velo) velo.addEventListener("click", () => alternarMenu(false));
    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && document.body.classList.contains("menu-abierto")) {
            alternarMenu(false);
            if (botonMenu) botonMenu.focus();
        }
    });

    // Confirmación antes de cancelar, desactivar o anular (identifica el registro y la consecuencia)
    document.addEventListener("click", (e) => {
        const el = e.target.closest("[data-confirmar]");
        if (el && !window.confirm(el.getAttribute("data-confirmar"))) {
            e.preventDefault();
        }
    });

    // Mientras se procesa una solicitud, el botón de confirmación queda deshabilitado.
    // Se espera un ciclo para respetar otros validadores que cancelen el envío.
    document.querySelectorAll('form[method="post"]').forEach((form) => {
        form.addEventListener("submit", (e) => {
            setTimeout(() => {
                if (e.defaultPrevented) return;
                form.querySelectorAll('button[type="submit"]').forEach((b) => {
                    b.disabled = true;
                    b.setAttribute("aria-busy", "true");
                });
            }, 0);
        });
    });

    // Al volver con el botón "atrás", reactivar los botones
    window.addEventListener("pageshow", (e) => {
        if (!e.persisted) return;
        document.querySelectorAll('button[aria-busy="true"]').forEach((b) => {
            b.disabled = false;
            b.removeAttribute("aria-busy");
        });
    });

    // Filtro rápido de tablas: <input data-filtro-tabla="idTabla">
    document.querySelectorAll("[data-filtro-tabla]").forEach((input) => {
        const tabla = document.getElementById(input.getAttribute("data-filtro-tabla"));
        if (!tabla) return;
        input.addEventListener("input", () => {
            const texto = input.value.trim().toLowerCase();
            tabla.querySelectorAll("tbody tr").forEach((fila) => {
                fila.hidden = texto !== "" && !fila.textContent.toLowerCase().includes(texto);
            });
        });
    });

    // Pantalla de login: usar un usuario de demostración
    document.querySelectorAll("[data-usar-usuario]").forEach((b) => {
        b.addEventListener("click", () => {
            const campo = document.getElementById("Usuario");
            const clave = document.getElementById("Clave");
            if (campo) campo.value = b.getAttribute("data-usar-usuario");
            if (clave) clave.focus();
        });
    });

    // Reglas de la contraseña: se marcan las que ya se cumplen mientras se escribe
    document.querySelectorAll("[data-reglas-clave]").forEach((lista) => {
        const campo = document.getElementById(lista.getAttribute("data-reglas-clave"));
        if (!campo) return;
        const reglas = {
            largo: (v) => v.length >= 8 && v.length <= 64,
            mayuscula: (v) => /\p{Lu}/u.test(v),
            minuscula: (v) => /\p{Ll}/u.test(v),
            numero: (v) => /\d/.test(v),
            simbolo: (v) => /[^\p{L}\d]/u.test(v)
        };
        const revisar = () => lista.querySelectorAll("[data-regla]").forEach((li) => {
            li.classList.toggle("cumple", reglas[li.getAttribute("data-regla")](campo.value));
        });
        campo.addEventListener("input", revisar);
        revisar();
    });

    // Roles: marcar o desmarcar todos los permisos de un módulo
    document.querySelectorAll("[data-marcar-grupo]").forEach((b) => {
        b.addEventListener("click", () => {
            const grupo = b.closest("fieldset");
            const casillas = [...grupo.querySelectorAll('input[type="checkbox"]')];
            const marcar = casillas.some((c) => !c.checked);
            casillas.forEach((c) => { c.checked = marcar; });
        });
    });

    // Vista previa de la fotografía antes de guardar
    document.querySelectorAll("[data-vista-previa]").forEach((input) => {
        const img = document.getElementById(input.getAttribute("data-vista-previa"));
        input.addEventListener("change", () => {
            const f = input.files && input.files[0];
            if (!f || !img) return;
            img.src = URL.createObjectURL(f);
            img.hidden = false;
        });
    });

    // Punto de venta: vuelto = monto recibido − total, calculado al digitar (VEN-013)
    document.querySelectorAll("[data-vuelto]").forEach((caja) => {
        const recibido = caja.querySelector("[data-monto-recibido]");
        const salida = caja.querySelector("[data-vuelto-salida]");
        const formato = new Intl.NumberFormat("es-CR", { style: "currency", currency: "CRC" });
        const calcular = () => {
            const total = parseFloat(caja.getAttribute("data-total") || "0");
            const monto = parseFloat(recibido.value);
            if (isNaN(monto)) { salida.textContent = "—"; return; }
            const vuelto = Math.round((monto - total) * 100) / 100;
            salida.textContent = vuelto < 0 ? "Falta " + formato.format(-vuelto) : formato.format(vuelto);
            salida.classList.toggle("texto-error", vuelto < 0);
        };
        recibido.addEventListener("input", calcular);
        caja.addEventListener("total-cambiado", calcular);
    });
})();
