namespace Unidad3_Persistencia_EFCore.Services;

/// <summary>
/// Servicio Scoped liviano (sin estado de datos propio) que avisa a la UI que las
/// tareas cambiaron en la base, para que componentes como el header del layout
/// puedan refrescar las estadísticas reales sin necesidad de sondear la base.
/// </summary>
public class TareasNotifier
{
    /// <summary>Se dispara después de cualquier operación de escritura exitosa sobre las tareas.</summary>
    public event Action? CambiosRealizados;

    /// <summary>Notifica a los suscriptores que hubo un cambio.</summary>
    public void NotificarCambio() => CambiosRealizados?.Invoke();
}
