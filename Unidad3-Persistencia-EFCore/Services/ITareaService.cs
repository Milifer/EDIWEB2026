using Unidad3_Persistencia_EFCore.Models;

namespace Unidad3_Persistencia_EFCore.Services;

public record ResultadoPaginado<T>(IReadOnlyList<T> Items, int Total, int Pagina, int TamanioPagina)
{
    public int TotalPaginas => TamanioPagina <= 0 ? 0 : (int)Math.Ceiling(Total / (double)TamanioPagina);
}

public record EstadisticasTareas(int Total, int Completadas, int Pendientes, int Vencidas);

public interface ITareaService
{
    Task<ResultadoPaginado<TareaEntity>> ObtenerPaginadoAsync(int pagina, int tamanioPagina, FiltroEstado filtro, string? busqueda);

    Task<TareaEntity?> ObtenerPorIdAsync(int id);

    Task<TareaEntity> CrearAsync(TareaEntity tarea);

    Task ActualizarAsync(TareaEntity tarea);

    Task EliminarAsync(int id);

    Task ToggleCompletadaAsync(int id);

    Task<EstadisticasTareas> ObtenerEstadisticasAsync();

    Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync();
}
