using System.ComponentModel.DataAnnotations;

namespace Unidad3_Persistencia_EFCore.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // Nombre de color de Bootstrap (primary, success, danger, warning, info, secondary...)
    // usado para pintar el badge de categoría en el listado de tareas.
    [Required]
    public string Color { get; set; } = "secondary";

    public ICollection<TareaEntity> Tareas { get; set; } = new List<TareaEntity>();
}
