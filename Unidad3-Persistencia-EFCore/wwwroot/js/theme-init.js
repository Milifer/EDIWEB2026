// Se carga de forma síncrona en <head>, antes de pintar la página,
// para aplicar el tema guardado y evitar el parpadeo (FOUC) al cambiar de tema.
(function () {
    try {
        var tema = localStorage.getItem("tema") || "light";
        document.documentElement.setAttribute("data-bs-theme", tema);
    } catch (e) {
        // localStorage no disponible (modo privado, etc.): se ignora y queda el tema claro por defecto.
    }
})();
