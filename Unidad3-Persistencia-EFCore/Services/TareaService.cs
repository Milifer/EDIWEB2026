using Microsoft.EntityFrameworkCore;
using Unidad3_Persistencia_EFCore.Data;
using Unidad3_Persistencia_EFCore.Models;

namespace Unidad3_Persistencia_EFCore.Services;

public class TareaService : ITareaService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly TareasNotifier _notifier;

    public TareaService(IDbContextFactory<AppDbContext> contextFactory, TareasNotifier notifier)
    {
        _contextFactory = contextFactory;
        _notifier = notifier;
    }

    public async Task<ResultadoPaginado<TareaEntity>> ObtenerPaginadoAsync(int pagina, int tamanioPagina, FiltroEstado filtro, string? busqueda)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Tareas.Include(t => t.Categoria).AsQueryable();

            query = filtro switch
            {
                FiltroEstado.Pendiente => query.Where(t => !t.Completada),
                FiltroEstado.Completada => query.Where(t => t.Completada),
                _ => query
            };

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(t => EF.Functions.Like(t.Titulo, $"%{busqueda}%"));
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.FechaVencimiento)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            return new ResultadoPaginado<TareaEntity>(items, total, pagina, tamanioPagina);
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudo cargar el listado de tareas.", ex);
        }
    }

    public async Task<TareaEntity?> ObtenerPorIdAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Tareas.Include(t => t.Categoria).FirstOrDefaultAsync(t => t.Id == id);
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudo obtener la tarea solicitada.", ex);
        }
    }

    public async Task<TareaEntity> CrearAsync(TareaEntity tarea)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            tarea.Id = 0;
            context.Tareas.Add(tarea);
            await context.SaveChangesAsync();
            _notifier.NotificarCambio();
            return tarea;
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudo guardar la nueva tarea. Intentá nuevamente.", ex);
        }
    }

    public async Task ActualizarAsync(TareaEntity tarea)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var existente = await context.Tareas.FirstOrDefaultAsync(t => t.Id == tarea.Id);
            if (existente is null)
            {
                return;
            }

            existente.Titulo = tarea.Titulo;
            existente.Descripcion = tarea.Descripcion;
            existente.Prioridad = tarea.Prioridad;
            existente.FechaVencimiento = tarea.FechaVencimiento;
            existente.Completada = tarea.Completada;
            existente.CategoriaId = tarea.CategoriaId;

            await context.SaveChangesAsync();
            _notifier.NotificarCambio();
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudieron guardar los cambios de la tarea. Intentá nuevamente.", ex);
        }
    }

    public async Task EliminarAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var tarea = await context.Tareas.FirstOrDefaultAsync(t => t.Id == id);
            if (tarea is null)
            {
                return;
            }

            context.Tareas.Remove(tarea);
            await context.SaveChangesAsync();
            _notifier.NotificarCambio();
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudo eliminar la tarea. Intentá nuevamente.", ex);
        }
    }

    public async Task ToggleCompletadaAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var tarea = await context.Tareas.FirstOrDefaultAsync(t => t.Id == id);
            if (tarea is null)
            {
                return;
            }

            tarea.Completada = !tarea.Completada;
            await context.SaveChangesAsync();
            _notifier.NotificarCambio();
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudo actualizar el estado de la tarea.", ex);
        }
    }

    public async Task<EstadisticasTareas> ObtenerEstadisticasAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var hoy = DateTime.Today;

            var total = await context.Tareas.CountAsync();
            var completadas = await context.Tareas.CountAsync(t => t.Completada);
            var pendientes = await context.Tareas.CountAsync(t => !t.Completada);
            var vencidas = await context.Tareas.CountAsync(t => !t.Completada && t.FechaVencimiento < hoy);

            return new EstadisticasTareas(total, completadas, pendientes, vencidas);
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudieron calcular las estadísticas.", ex);
        }
    }

    public async Task<IReadOnlyList<Categoria>> ObtenerCategoriasAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Categorias.OrderBy(c => c.Nombre).ToListAsync();
        }
        catch (Exception ex)
        {
            throw new TareaPersistenciaException("No se pudieron cargar las categorías.", ex);
        }
    }
}
