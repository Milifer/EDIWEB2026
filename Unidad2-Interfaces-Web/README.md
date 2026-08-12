# Unidad 2 — Interfaces Web

Mini proyecto: **Rediseño de la Interfaz Visual** del Gestor de Tareas Personal, sobre la base
funcional de la [Unidad 1](../Unidad1-Fundamentos-Blazor).

## Funcionalidades agregadas

- **HTML5 semántico**: `<header>`, `<nav>` (en `NavMenu`), `<main>` y `<footer>` en el layout
  principal; cada tarea del listado es un `<article>` independiente.
- **CSS Isolation**: estilos por componente en `MainLayout.razor.css`, `NavMenu.razor.css`,
  `ThemeToggle.razor.css`, `Listado.razor.css`, `Crear.razor.css` y `Editar.razor.css`.
- **Variables CSS globales**: paleta de colores y tipografía definidas como custom properties
  en `wwwroot/app.css`, reutilizadas por todos los componentes y sincronizadas con el atributo
  `data-bs-theme` de Bootstrap 5.3 para el modo oscuro.
- **Bootstrap 5**: el listado pasó de tabla a una grilla de tarjetas (`cards`) responsive, con
  badges de prioridad y botones con íconos (Bootstrap Icons).
- **Diseño Mobile-First**: probado y funcional desde 375px de ancho (navbar colapsable, tarjetas
  apiladas en una columna, filtros que se acomodan al ancho disponible).
- **Modo oscuro con JS Interop**: toggle en el navbar que persiste la preferencia en
  `localStorage` (`wwwroot/js/site.js` + `ThemeToggle.razor`). Un script mínimo
  (`wwwroot/js/theme-init.js`) aplica el tema guardado antes del primer render para evitar el
  parpadeo (FOUC).
- **JS Interop — notificaciones de vencidas**: al entrar al listado se calcula cuántas tareas
  están vencidas y se dispara una notificación del navegador (`Notification` API) además de un
  banner visible en la página.
- **JS Interop — copiar al portapapeles**: cada tarjeta tiene un botón que copia los datos de la
  tarea (`navigator.clipboard`) y muestra una confirmación visual temporal.

## Cómo ejecutar

```bash
dotnet run
```

Abrir la URL indicada por la consola (por ejemplo `http://localhost:5272`).

> Nota: correr el proyecto con `dotnet run` normal (no `--no-launch-profile`) para que tome el
> entorno `Development` de `launchSettings.json`; en ese entorno Blazor sirve automáticamente el
> CSS aislado (`*.styles.css`). En `Production` ese bundle solo se genera al publicar la app.

## Estructura nueva/relevante

```
wwwroot/
  app.css               Variables CSS globales (paleta + tipografía) y modo oscuro
  js/theme-init.js       Aplica el tema guardado antes del primer render (evita FOUC)
  js/site.js              Módulo JS Interop: tema, notificaciones y portapapeles
  lib/bootstrap-icons/    Íconos de Bootstrap (con sus fuentes, sin CDN)
Components/Layout/
  ThemeToggle.razor       Botón de modo oscuro/claro (JS Interop + localStorage)
  NavMenu.razor            <nav> con NavLink, íconos y el ThemeToggle
  MainLayout.razor         <header>/<main>/<footer> semánticos
Components/Pages/Tareas/
  Listado.razor            Grilla de <article> (cards), aviso de vencidas, copiar al portapapeles
```
