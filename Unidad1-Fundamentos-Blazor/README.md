# Unidad 1 — Fundamentos de Blazor

Mini proyecto: **Gestor de Tareas Personal**. CRUD de tareas en memoria construido con Blazor Web App
(.NET 8, render mode Interactive Server) y Bootstrap 5.

## Funcionalidades

- Listado de tareas con filtro por estado (todas / pendiente / completada).
- Alta de tareas: título, descripción, prioridad y fecha de vencimiento.
- Edición de cualquier campo de una tarea existente.
- Eliminación con modal de confirmación (HTML/CSS puro, sin JavaScript externo).
- Toggle de estado (completada / pendiente) con el switch de Bootstrap.
- Estadísticas en el header: total, completadas y pendientes, actualizadas en tiempo real.
- Validación completa con Data Annotations (`[Required]`, `[StringLength]`, etc.).
- Estado de la aplicación manejado por `TareasState`, registrado como servicio **Scoped**.
- Navegación con `NavLink` y rutas con parámetros (`/tareas/editar/{Id:int}`).
- Diseño responsive con Bootstrap 5.

## Cómo ejecutar

```bash
dotnet run
```

Abrir la URL indicada por la consola (por ejemplo `http://localhost:5271`).

## Estructura del proyecto

```
Models/            TareaModel, PrioridadTarea, FiltroEstado
Services/          TareasState (Scoped, con datos semilla en memoria)
Components/
  Layout/          MainLayout (header con estadísticas) y NavMenu (NavLink)
  Pages/Tareas/     Listado, Crear, Editar
```

## Notas técnicas

- Se usa la plantilla unificada **Blazor Web App** con render mode `InteractiveServer` global
  (equivalente funcional al clásico "Blazor Server"), ya que la plantilla `blazorserver` fue
  discontinuada a partir de .NET 8.
- Los datos viven en memoria dentro de `TareasState`; se reinician al reiniciar la aplicación
  (se reemplaza por persistencia real en la Unidad 3).
