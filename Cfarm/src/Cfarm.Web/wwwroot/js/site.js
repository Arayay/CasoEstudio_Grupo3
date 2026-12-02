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
})();
