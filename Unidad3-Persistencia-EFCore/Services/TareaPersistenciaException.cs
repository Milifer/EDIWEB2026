namespace Unidad3_Persistencia_EFCore.Services;

/// <summary>
/// Excepción con un mensaje amigable para mostrar directamente en la UI cuando falla
/// una operación contra la base de datos, sin exponer detalles internos de EF Core o
/// SQLite al usuario final. La excepción original queda disponible en <see cref="Exception.InnerException"/>.
/// </summary>
public class TareaPersistenciaException : Exception
{
    /// <summary>Crea la excepción.</summary>
    /// <param name="message">Mensaje entendible para mostrar en la UI.</param>
    /// <param name="innerException">Excepción original lanzada por EF Core/SQLite.</param>
    public TareaPersistenciaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
