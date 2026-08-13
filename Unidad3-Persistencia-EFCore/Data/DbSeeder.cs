using Microsoft.EntityFrameworkCore;
using Unidad3_Persistencia_EFCore.Models;

namespace Unidad3_Persistencia_EFCore.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Categorias.AnyAsync())
        {
            return;
        }

        var trabajo = new Categoria { Nombre = "Trabajo", Color = "primary" };
        var personal = new Categoria { Nombre = "Personal", Color = "info" };
        var estudio = new Categoria { Nombre = "Estudio", Color = "warning" };
        var hogar = new Categoria { Nombre = "Hogar", Color = "success" };
        var salud = new Categoria { Nombre = "Salud", Color = "danger" };

        context.Categorias.AddRange(trabajo, personal, estudio, hogar, salud);

        var hoy = DateTime.Today;

        context.Tareas.AddRange(
            new TareaEntity
            {
                Titulo = "Preparar presentación del proyecto",
                Descripcion = "Armar las diapositivas para la defensa final.",
                Prioridad = PrioridadTarea.Alta,
                FechaVencimiento = hoy.AddDays(3),
                Categoria = trabajo
            },
            new TareaEntity
            {
                Titulo = "Revisar código del módulo de tareas",
                Descripcion = "Hacer code review antes de mergear a develop.",
                Prioridad = PrioridadTarea.Media,
                FechaVencimiento = hoy.AddDays(-1),
                Completada = true,
                Categoria = trabajo
            },
            new TareaEntity
            {
                Titulo = "Actualizar README",
                Descripcion = "Agregar instrucciones de instalación y capturas.",
                Prioridad = PrioridadTarea.Baja,
                FechaVencimiento = hoy.AddDays(5),
                Categoria = trabajo
            },
            new TareaEntity
            {
                Titulo = "Pagar tarjeta de crédito",
                Descripcion = "Vencimiento del resumen mensual.",
                Prioridad = PrioridadTarea.Alta,
                FechaVencimiento = hoy.AddDays(-2),
                Categoria = personal
            },
            new TareaEntity
            {
                Titulo = "Renovar DNI",
                Descripcion = "Sacar turno en el registro civil.",
                Prioridad = PrioridadTarea.Media,
                FechaVencimiento = hoy.AddDays(10),
                Categoria = personal
            },
            new TareaEntity
            {
                Titulo = "Estudiar para el parcial de EF Core",
                Descripcion = "Repasar migraciones, DbContextFactory y LINQ.",
                Prioridad = PrioridadTarea.Alta,
                FechaVencimiento = hoy.AddDays(2),
                Categoria = estudio
            },
            new TareaEntity
            {
                Titulo = "Entregar trabajo práctico de Blazor",
                Descripcion = "Subir el proyecto al campus virtual.",
                Prioridad = PrioridadTarea.Media,
                FechaVencimiento = hoy.AddDays(-5),
                Completada = true,
                Categoria = estudio
            },
            new TareaEntity
            {
                Titulo = "Limpiar el patio",
                Descripcion = "Barrer y sacar la basura de jardín.",
                Prioridad = PrioridadTarea.Baja,
                FechaVencimiento = hoy.AddDays(4),
                Categoria = hogar
            },
            new TareaEntity
            {
                Titulo = "Arreglar la canilla de la cocina",
                Descripcion = "Pierde agua, llamar al plomero.",
                Prioridad = PrioridadTarea.Media,
                FechaVencimiento = hoy.AddDays(-3),
                Categoria = hogar
            },
            new TareaEntity
            {
                Titulo = "Turno con el dentista",
                Descripcion = "Control semestral.",
                Prioridad = PrioridadTarea.Media,
                FechaVencimiento = hoy.AddDays(1),
                Categoria = salud
            }
        );

        await context.SaveChangesAsync();
    }
}
