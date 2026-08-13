# Changelog

Todos los cambios notables de este proyecto se documentan en este archivo.

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/),
y el proyecto usa versionado por unidad (no SemVer estricto, dado que es un
trabajo académico incremental).

## [0.4.0] — Unidad 4: Integración, buenas prácticas y despliegue

### Added
- Comentarios XML (`///`) en `ITareaService` y `TareaService`, documentando
  contrato, parámetros, retornos y excepciones.
- README profesional con tecnologías, diagramas de arquitectura (Mermaid),
  capturas de pantalla e instrucciones de instalación y despliegue.
- `CHANGELOG.md` (este archivo).
- `Dockerfile` y `render.yaml` para desplegar en Render.com.
- Workflow de CI/CD en GitHub Actions (`.github/workflows/ci-cd.yml`):
  build automático en cada push/PR y disparo del deploy en Render al
  mergear a `main`.
- Git Flow: ramas `main`/`develop`/`feature/*` y Pull Requests con
  [Conventional Commits](https://www.conventionalcommits.org/es/v1.0.0/).

### Changed
- `Program.cs`: se agrega `UseForwardedHeaders` para funcionar correctamente
  detrás del proxy HTTPS de Render.

## [0.3.0] — Unidad 3: Persistencia con EF Core

### Added
- Persistencia real con SQLite + Entity Framework Core, usando
  `IDbContextFactory<AppDbContext>`.
- Entidades `TareaEntity` y `Categoria`, con relación uno-a-muchos.
- Migración inicial y seed automático (5 categorías, 10 tareas) al iniciar
  la aplicación.
- Capa de servicios `ITareaService`/`TareaService`: CRUD completo,
  paginación, búsqueda de tareas por título con `LIKE` y estadísticas
  calculadas con consultas reales a la base.
- Manejo de errores con `TareaPersistenciaException` y mensajes amigables
  en la UI, más un `ErrorBoundary` en el layout principal.
- Selector de categoría en los formularios de alta y edición.

### Changed
- Los componentes de Blazor (`Listado`, `Crear`, `Editar`, `MainLayout`)
  se refactorizan para consumir `ITareaService` en lugar del estado en
  memoria de la Unidad 2.

## [0.2.0] — Unidad 2: Interfaces Web

### Added
- HTML5 semántico (`header`, `nav`, `main`, `article`, `footer`).
- CSS Isolation en 5 componentes (`MainLayout`, `NavMenu`, `ThemeToggle`,
  `Listado`, `Editar`).
- Variables CSS globales (paleta y tipografía) en `wwwroot/app.css`.
- Rediseño con Bootstrap 5: grillas responsive, cards, badges y botones
  con iconos.
- Diseño mobile-first, probado desde 375px de ancho.
- Modo oscuro con JS Interop y persistencia en `localStorage`.
- JS Interop: notificación de tareas vencidas y copiar información de una
  tarea al portapapeles.

## [0.1.0] — Unidad 1: Fundamentos de Blazor

### Added
- Gestor de Tareas Personal inicial: listado con filtro por estado, alta,
  edición y eliminación (con modal de confirmación en HTML/CSS puro) de
  tareas.
- Toggle de estado completada/pendiente y estadísticas en el header.
- Validación con Data Annotations.
- Estado de la aplicación en `TareasState`, servicio `Scoped`.
- Navegación con `NavLink` y rutas con parámetros.
- Diseño responsive con Bootstrap 5.
