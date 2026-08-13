# Unidad 3/4 — Gestor de Tareas Personal (persistencia + integración)

Aplicación **Gestor de Tareas Personal** construida con **Blazor Web App** (.NET 8, render mode
Interactive Server), con persistencia real en **SQLite + Entity Framework Core**. Este proyecto
es el resultado acumulado de las Unidades 1 a 4: parte de la base funcional de las Unidades 1 y 2
([ver detalle](../Unidad2-Interfaces-Web/README.md)), agrega persistencia real en la Unidad 3, y
en la Unidad 4 se profesionaliza con documentación, CI/CD y despliegue público.

> 🔗 **URL pública**: _pendiente — se agrega acá una vez desplegado en Render.com (ver sección
> [Despliegue](#despliegue-en-rendercom))._

## Tecnologías

| Capa | Tecnología |
|---|---|
| UI | Blazor Web App, render mode Interactive Server, Bootstrap 5 + Bootstrap Icons |
| Backend | .NET 8, ASP.NET Core |
| Persistencia | Entity Framework Core 8 + SQLite, `IDbContextFactory<AppDbContext>` |
| JS Interop | Modo oscuro persistente, notificaciones de tareas vencidas, copiar al portapapeles |
| CI/CD | GitHub Actions (build + deploy) |
| Hosting | Render.com (contenedor Docker, plan free) |

## Funcionalidades

- Listado de tareas con filtro por estado, búsqueda por título (`LIKE`) y paginación.
- Alta y edición de tareas: título, descripción, categoría, prioridad y fecha de vencimiento,
  con validación completa por Data Annotations.
- Eliminación con modal de confirmación (HTML/CSS puro).
- Toggle de estado completada/pendiente.
- Estadísticas reales en el header (total, completadas, pendientes, vencidas), calculadas con
  consultas a la base de datos.
- Categorías con relación uno-a-muchos hacia las tareas, mostradas como badge de color en cada
  tarjeta.
- Modo oscuro con JS Interop y persistencia en `localStorage`.
- Notificación del navegador para tareas vencidas y botón para copiar los datos de una tarea al
  portapapeles.
- Manejo de errores: los fallos de acceso a datos se muestran como un mensaje entendible en la
  UI (`TareaPersistenciaException`), sin romper la aplicación.

## Arquitectura

```mermaid
flowchart LR
    subgraph Navegador
        UI["Componentes Blazor<br/>(Listado / Crear / Editar / MainLayout)"]
    end

    subgraph "Servidor ASP.NET Core"
        UI -- "Interactive Server<br/>(SignalR)" --> Svc["ITareaService / TareaService"]
        Svc --> Notif["TareasNotifier<br/>(refresca estadísticas del header)"]
        Svc --> Factory["IDbContextFactory&lt;AppDbContext&gt;"]
        Factory --> Ctx["AppDbContext<br/>(EF Core)"]
    end

    Ctx --> DB[("SQLite<br/>tareas.db")]

    style DB fill:#eef,stroke:#446
```

### Modelo de datos

```mermaid
erDiagram
    CATEGORIA ||--o{ TAREA : contiene
    CATEGORIA {
        int Id
        string Nombre
        string Color
    }
    TAREA {
        int Id
        string Titulo
        string Descripcion
        int Prioridad
        datetime FechaVencimiento
        bool Completada
        datetime FechaCreacion
        int CategoriaId
    }
```

## Capturas de pantalla

> ⚠️ Pendiente: no pude generar capturas reales desde este entorno (Smart App Control de Windows
> bloqueó la ejecución local del binario recién compilado — no es un problema del código). Para
> completarlas: correr `dotnet run` en esta carpeta, abrir `http://localhost:5041/` y
> `http://localhost:5041/tareas/crear` en el navegador, y pegar las capturas en
> `docs/screenshots/listado.png` y `docs/screenshots/crear.png`. Después referenciarlas acá con
> `![Listado de tareas](docs/screenshots/listado.png)`.

## Cómo ejecutar localmente

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd Unidad3-Persistencia-EFCore
dotnet run
```

Al iniciar, la aplicación aplica automáticamente las migraciones pendientes y siembra datos de
ejemplo (5 categorías, 10 tareas) si la base está vacía. Abrir la URL indicada por la consola
(por ejemplo `http://localhost:5041`).

La base SQLite se crea como `tareas.db` en la carpeta del proyecto; se puede borrar sin problema
para volver a partir de datos limpios (se vuelve a sembrar en el próximo arranque).

## Despliegue en Render.com

El proyecto incluye un `Dockerfile` y un `render.yaml` (Render "Blueprint") listos para desplegar:

1. Crear una cuenta gratis en [render.com](https://render.com) (podés entrar con GitHub).
2. **New +** → **Blueprint** → seleccionar este repositorio. Render detecta `render.yaml`
   automáticamente y configura el servicio Docker apuntando a `Unidad3-Persistencia-EFCore/`.
3. Cuando termine el primer deploy, Render entrega una URL pública tipo
   `https://<nombre-del-servicio>.onrender.com`.
4. (Opcional, para que el deploy se dispare desde GitHub Actions) En el dashboard del servicio →
   **Settings** → **Deploy Hook**, copiar la URL y cargarla como secret `RENDER_DEPLOY_HOOK_URL`
   en GitHub (**Settings → Secrets and variables → Actions** del repositorio).

> **Limitación conocida del plan free**: el disco es efímero. Cada vez que el servicio se
> redespliega o se reactiva tras estar inactivo, la base SQLite se recrea desde cero (migraciones
> + datos semilla). Es un comportamiento esperado del hosting gratuito, no un bug — para
> persistencia real entre reinicios haría falta un plan pago con disco persistente o una base
> gestionada aparte.

## CI/CD

`.github/workflows/ci-cd.yml` corre en cada push/PR a `main`/`develop`:

- **build**: `dotnet restore` + `dotnet build` de este proyecto.
- **deploy** (solo en push a `main`, después de un build exitoso): dispara el Deploy Hook de
  Render si el secret `RENDER_DEPLOY_HOOK_URL` está configurado.

## Estructura del proyecto

```
Data/
  AppDbContext.cs              DbContext (Tareas, Categorias)
  AppDbContextModelSnapshot.cs Snapshot del modelo para EF Core Migrations
  DbSeeder.cs                  Seed idempotente (5 categorías, 10 tareas)
Migrations/                    Migración inicial de EF Core
Models/
  TareaEntity.cs, Categoria.cs Entidades con Data Annotations
  PrioridadTarea.cs, FiltroEstado.cs
Services/
  ITareaService.cs / TareaService.cs   CRUD + paginación + búsqueda + estadísticas
  TareasNotifier.cs                    Notifica cambios para refrescar el header
  TareaPersistenciaException.cs        Excepción con mensaje amigable para la UI
Components/
  Layout/       MainLayout (header con estadísticas reales), NavMenu, ThemeToggle
  Pages/Tareas/ Listado (búsqueda + paginación), Crear, Editar
Dockerfile, .dockerignore, render.yaml   Despliegue en Render.com
```

## Flujo de trabajo (Git Flow)

Este repositorio sigue un esquema de ramas simple:

- `main`: versión estable, lista para desplegar.
- `develop`: integración de features antes de pasar a `main`.
- `feature/<nombre>`: una rama por unidad de trabajo, mergeada a `develop` vía Pull Request.

Los commits siguen [Conventional Commits](https://www.conventionalcommits.org/es/v1.0.0/)
(`feat:`, `fix:`, `docs:`, `ci:`, etc.).
