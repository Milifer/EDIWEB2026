namespace Unidad3_Persistencia_EFCore.Services;

// Servicio Scoped liviano (sin estado de datos) que avisa a la UI que las tareas
// cambiaron en la base, para que el header pueda refrescar las estadísticas reales.
public class TareasNotifier
{
    public event Action? CambiosRealizados;

    public void NotificarCambio() => CambiosRealizados?.Invoke();
}
