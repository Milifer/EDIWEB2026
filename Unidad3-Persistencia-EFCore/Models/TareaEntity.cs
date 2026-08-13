using System.ComponentModel.DataAnnotations;

namespace Unidad3_Persistencia_EFCore.Models;

public class TareaEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(7);

    public bool Completada { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }
}
