namespace Unidad3_Persistencia_EFCore.Services;

// Excepción con mensaje amigable para mostrar en la UI cuando falla
// una operación contra la base de datos, sin exponer detalles internos de EF/Sqlite.
public class TareaPersistenciaException : Exception
{
    public TareaPersistenciaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
