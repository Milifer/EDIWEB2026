using Unidad1_Fundamentos_Blazor.Models;

namespace Unidad1_Fundamentos_Blazor.Services;

// Servicio de estado registrado como Scoped: cada circuito/usuario de Blazor Server
// tiene su propia instancia y su propia lista de tareas en memoria.
public class TareasState
{
    private readonly List<TareaModel> _tareas = new();
    private int _nextId = 1;

    public event Action? OnChange;

    public TareasState()
    {
        SembrarDatos();
    }

    public IReadOnlyList<TareaModel> Tareas => _tareas.AsReadOnly();

    public int Total => _tareas.Count;
    public int Completadas => _tareas.Count(t => t.Completada);
    public int Pendientes => _tareas.Count(t => !t.Completada);

    public IEnumerable<TareaModel> Filtrar(FiltroEstado filtro) => filtro switch
    {
        FiltroEstado.Pendiente => _tareas.Where(t => !t.Completada),
        FiltroEstado.Completada => _tareas.Where(t => t.Completada),
        _ => _tareas
    };

    public TareaModel? ObtenerPorId(int id) => _tareas.FirstOrDefault(t => t.Id == id);

    public void Agregar(TareaModel tarea)
    {
        tarea.Id = _nextId++;
        _tareas.Add(tarea);
        NotificarCambio();
    }

    public void Actualizar(TareaModel tarea)
    {
        var existente = ObtenerPorId(tarea.Id);
        if (existente is null) return;

        existente.Titulo = tarea.Titulo;
        existente.Descripcion = tarea.Descripcion;
        existente.Prioridad = tarea.Prioridad;
        existente.FechaVencimiento = tarea.FechaVencimiento;
        existente.Completada = tarea.Completada;
        NotificarCambio();
    }

    public void Eliminar(int id)
    {
        var tarea = ObtenerPorId(id);
        if (tarea is not null)
        {
            _tareas.Remove(tarea);
            NotificarCambio();
        }
    }

    public void ToggleCompletada(int id)
    {
        var tarea = ObtenerPorId(id);
        if (tarea is not null)
        {
            tarea.Completada = !tarea.Completada;
            NotificarCambio();
        }
    }

    private void NotificarCambio() => OnChange?.Invoke();

    private void SembrarDatos()
    {
        Agregar(new TareaModel
        {
            Titulo = "Preparar presentación del proyecto",
            Descripcion = "Armar las diapositivas para la defensa final.",
            Prioridad = PrioridadTarea.Alta,
            FechaVencimiento = DateTime.Today.AddDays(3)
        });
        Agregar(new TareaModel
        {
            Titulo = "Revisar código del módulo de tareas",
            Descripcion = "Hacer code review antes de mergear a develop.",
            Prioridad = PrioridadTarea.Media,
            FechaVencimiento = DateTime.Today.AddDays(1),
            Completada = true
        });
        Agregar(new TareaModel
        {
            Titulo = "Actualizar README",
            Descripcion = "Agregar instrucciones de instalación y capturas.",
            Prioridad = PrioridadTarea.Baja,
            FechaVencimiento = DateTime.Today.AddDays(5)
        });
    }
}
