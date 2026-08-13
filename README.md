# Gestor de Tareas Personal — Proyecto Blazor

Proyecto integrador desarrollado a lo largo de 4 unidades, donde cada carpeta representa
el entregable de una unidad y evoluciona sobre la misma aplicación: un **Gestor de Tareas Personal**
construido con Blazor.

## Estructura del repositorio

| Carpeta | Unidad | Contenido |
|---|---|---|
| [`Unidad1-Fundamentos-Blazor/`](Unidad1-Fundamentos-Blazor) | Unidad 1 — Fundamentos de Blazor | CRUD de tareas en memoria, `TareasState` (Scoped), validación con Data Annotations, navegación con `NavLink` y rutas con parámetros. |
| [`Unidad2-Interfaces-Web/`](Unidad2-Interfaces-Web) | Unidad 2 — Interfaces Web | Rediseño visual: HTML5 semántico, CSS Isolation, variables CSS globales, modo oscuro con JS Interop, mobile-first. |
| [`Unidad3-Persistencia-EFCore/`](Unidad3-Persistencia-EFCore) | Unidad 3 — Persistencia con EF Core | Persistencia real con SQLite + EF Core, entidades `TareaEntity` y `Categoria`, migraciones, seed data, `ITareaService`. |
| *(sin carpeta propia)* | Unidad 4 — Integración y Despliegue | Proyecto integrador final: se aplicó directamente sobre `Unidad3-Persistencia-EFCore/` (no es una copia nueva) — XML docs, README profesional, CHANGELOG, CI/CD con GitHub Actions y despliegue en Render.com. Ver el [README de esa carpeta](Unidad3-Persistencia-EFCore/README.md) para el detalle y la URL pública. |

`Unidad4-Integracion-Despliegue/` quedó como carpeta vacía: se decidió no duplicar el proyecto
para esta unidad y trabajar directamente sobre `Unidad3-Persistencia-EFCore/`, que es la app
final que se documenta y se despliega.

Cada carpeta de unidad (1 a 3) es un proyecto .NET independiente y ejecutable (tiene su propio
`.csproj`), para poder evaluar el avance de cada etapa por separado.

## Cómo ejecutar una unidad

```bash
cd Unidad1-Fundamentos-Blazor
dotnet run
```

Luego abrir la URL que indique la consola (por ejemplo `http://localhost:5271`).

## Tecnologías

- .NET 8 / Blazor Web App (render mode Interactive Server)
- Bootstrap 5
- Entity Framework Core + SQLite (a partir de la Unidad 3)
- GitHub Actions (Unidad 4)
