# Gestor de Tareas Personal — Proyecto Blazor

Proyecto integrador desarrollado a lo largo de 4 unidades, donde cada carpeta representa
el entregable de una unidad y evoluciona sobre la misma aplicación: un **Gestor de Tareas Personal**
construido con Blazor.

## Estructura del repositorio

| Carpeta | Unidad | Contenido |
|---|---|---|
| [`Unidad1-Fundamentos-Blazor/`](Unidad1-Fundamentos-Blazor) | Unidad 1 — Fundamentos de Blazor | CRUD de tareas en memoria, `TareasState` (Scoped), validación con Data Annotations, navegación con `NavLink` y rutas con parámetros. |
| `Unidad2-Interfaces-Web/` | Unidad 2 — Interfaces Web | Rediseño visual: HTML5 semántico, CSS Isolation, variables CSS globales, modo oscuro con JS Interop, mobile-first. |
| `Unidad3-Persistencia-EFCore/` | Unidad 3 — Persistencia con EF Core | Persistencia real con SQLite + EF Core, entidades `TareaEntity` y `Categoria`, migraciones, seed data, `ITareaService`. |
| `Unidad4-Integracion-Despliegue/` | Unidad 4 — Integración y Despliegue | Proyecto integrador final: CI/CD, documentación técnica, changelog y despliegue público. |

Cada carpeta de unidad es un proyecto .NET independiente y ejecutable (tiene su propio `.csproj`),
para poder evaluar el avance de cada etapa por separado.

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
