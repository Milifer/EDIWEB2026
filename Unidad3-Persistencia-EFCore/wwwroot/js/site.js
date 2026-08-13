// Módulo de JS Interop del Gestor de Tareas: tema oscuro persistente,
// notificaciones de tareas vencidas y copiado al portapapeles.

export function obtenerTema() {
    return localStorage.getItem("tema") || "light";
}

export function establecerTema(tema) {
    localStorage.setItem("tema", tema);
    document.documentElement.setAttribute("data-bs-theme", tema);
}

export async function copiarAlPortapapeles(texto) {
    try {
        await navigator.clipboard.writeText(texto);
        return true;
    } catch (e) {
        return false;
    }
}

export function notificarTareasVencidas(cantidad) {
    if (cantidad <= 0 || !("Notification" in window)) {
        return;
    }

    const mostrarAviso = () => {
        const plural = cantidad === 1 ? "" : "s";
        new Notification("Tareas vencidas", {
            body: `Tenés ${cantidad} tarea${plural} vencida${plural}.`
        });
    };

    if (Notification.permission === "granted") {
        mostrarAviso();
    } else if (Notification.permission !== "denied") {
        Notification.requestPermission().then((permiso) => {
            if (permiso === "granted") {
                mostrarAviso();
            }
        });
    }
}
