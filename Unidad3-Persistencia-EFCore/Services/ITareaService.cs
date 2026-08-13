using Unidad3_Persistencia_EFCore.Models;

namespace Unidad3_Persistencia_EFCore.Services;

/// <summary>
/// Resultado de una consulta paginada: la página de elementos solicitada
/// junto con el total de registros que cumplen el filtro (sin paginar).
/// </summary>
/// <typeparam name="T">Tipo de los elementos devueltos.</typeparam>
/// <param name="Items">Elementos de la página actual.</param>
/// <param name="Total">Cantidad total de registros que cumplen el filtro, en todas las páginas.</param>
/// <param name="Pagina">Número de página solicitada (1-based).</param>
/// <param name="TamanioPagina">Cantidad de elementos por página.</param>
public record ResultadoPaginado<T>(IReadOnlyList<T> Items, int Total, int Pagina, int TamanioPagina)
{
    /// <summary>Cantidad total de páginas disponibles según <see cref="Total"/> y <see cref="TamanioPagina"/>.</summary>
    public int TotalPaginas => TamanioPagina <= 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanioPagina);
}

/// <summary>
/// Estadísticas de tareas calculadas en tiempo real contra la base de datos
/// (no sobre una lista en memoria), usadas por el header de la aplicación.
/// </summary>
/// <param name="Total">Cantidad total de tareas.</param>
/// <param name="Completadas">Cantidad de tareas marcadas como completadas.</param>
/// <param name="Pendientes">Cantidad de tareas pendientes.</param>
/// <param name="Vencidas">Cantidad de tareas pendientes cuya fecha de vencimiento ya pasó.</param>
public record EstadisticasTareas(int Total, int Completadas, int Pendientes, int Vencidas);

/// <summary>
/// Capa de servicios para operar sobre las tareas persistidas en la base de datos.
/// Encapsula el acceso a <see cref="Unidad3_Persistencia_EFCore.Data.AppDbContext"/>
/// para que los componentes de Blazor no dependan directamente de Entity Framework Core.
/// </summary>
public interface ITareaService
{
    /// <summary>
    /// Obtiene una página de tareas aplicando filtro por estado y búsqueda por título.
    /// </summary>
    /// <param name="pagina">Número de página a obtener (1-based).</param>
    /// <param name="tamanioPagina">Cantidad de tareas por página.</param>
    /// <param name="filtro">Filtro por estado (todas, pendientes o completadas).</param>
    /// <param name="busqueda">Texto a buscar en el título de la tarea (usa <c>LIKE</c>); se ignora si es nulo o vacío.</param>
    /// <returns>La página de tareas solicitada junto con el total de coincidencias.</returns>
    /// <exception cref="TareaPersistenciaException">Si falla la consulta contra la base de datos.</exception>
    Task<ResultadoPaginado<TareaEntity>> ObtenerPaginadoAsync(int pagina, int tamanioPagina, FiltroEstado filtro, string? busqueda);

    /// <summary>Obtiene una tarea por su identificador, incluyendo su categoría.</summary>
    /// <param name="id">Identificador de la tarea.</param>
    /// <returns>La tarea encontrada, o <see langword="null"/> si no existe.</returns>
    /// <exception cref="TareaPersistenciaException">Si falla la consulta contra la base de datos.</exception>
    Task<TareaEntity?> ObtenerPorIdAsync(int id);

    /// <summary>Crea una nueva tarea.</summary>
    /// <param name="tarea">Datos de la tarea a crear. Se ignora cualquier <see cref="TareaEntity.Id"/> recibido.</param>
    /// <returns>La tarea creada, con el <see cref="TareaEntity.Id"/> asignado por la base de datos.</returns>
    /// <exception cref="TareaPersistenciaException">Si falla el guardado en la base de datos.</exception>
    Task<TareaEntity> CrearAsync(TareaEntity tarea);

    /// <summary>Actualiza los datos de una tarea existente. No hace nada si la tarea no existe.</summary>
    /// <param name="tarea">Datos actualizados de la tarea (identificada por <see cref="TareaEntity.Id"/>).</param>
    /// <exception cref="TareaPersistenciaException">Si falla el guardado en la base de datos.</exception>
    Task ActualizarAsync(TareaEntity tarea);

    /// <summary>Elimina una tarea. No hace nada si la tarea no existe.</summary>
    /// <param name="id">Identificador de la tarea a eliminar.</param>
    /// <exception cref="TareaPersistenciaException">Si falla la eliminación en la base de datos.</exception>
    Task EliminarAsync(int id);

    /// <summary>Alterna el estado completada/pendiente de una tarea. No hace nada si la tarea no existe.</summary>
    /// <param name="id">Identificador de la tarea.</param>
    /// <exception cref="TareaPersistenciaException">Si falla el guardado en la base de datos.</exception>
    Task ToggleCompletadaAsync(int id);

    /// <summary>Calcula las estadísticas de tareas (total, completadas, pendientes, vencidas) contra la base de datos.</summary>
    /// <exception cref="TareaPersistenciaException">Si falla la consulta contra la base de datos.</exception>
    Task<EstadisticasTareas> ObtenerEstadisticasAsync();

    /// <summary>Obtiene todas las categorías disponibles, ordenadas por nombre.</summary>
    /// <exception cref="TareaPersistenciaException">Si falla la consulta contra la base de datos.</exception>
    Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync();
}
