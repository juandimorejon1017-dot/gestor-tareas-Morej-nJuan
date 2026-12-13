// GestorTareas: ejercicio integral de la Guía de Git y GitHub (UTN - FICA)
Console.OutputEncoding = System.Text.Encoding.UTF8;

var tareas = new List<Tarea>();
bool salir = false;

while (!salir)
{
    MostrarMenu();
    string? opcion = Console.ReadLine();
    if (opcion is null) break;

    switch (opcion.Trim())
    {
        case "1":
            AgregarTarea(tareas);
            break;
        case "2":
            ListarTareas(tareas);
            break;
        case "3":
            MarcarComoHecha(tareas);
            break;
        case "4":
            EliminarTarea(tareas);
            break;
        case "5":
            salir = true;
            Console.WriteLine("Programa finalizado. Hasta luego.");
            break;
        default:
            Console.WriteLine("Opción no válida. Elija un número del 1 al 5.");
            break;
    }
}

static void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== GESTOR DE TAREAS =====");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Elija una opción: ");
}

// Opción 1: agregar tarea
static void AgregarTarea(List<Tarea> tareas)
{
    Console.Write("Nombre de la tarea: ");
    string nombre = (Console.ReadLine() ?? "").Trim();
    if (nombre == "")
    {
        Console.WriteLine("El nombre no puede estar vacío.");
        return;
    }
    Console.Write("Prioridad (1 = alta, 2 = media, 3 = baja): ");
    int prioridad;
    while (!int.TryParse(Console.ReadLine(), out prioridad) || prioridad < 1 || prioridad > 3)
    {
        Console.Write("Prioridad no válida. Escriba 1, 2 o 3: ");
    }
    tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
    Console.WriteLine($"Tarea \"{nombre}\" agregada.");
}

// Opción 2: listar tareas ordenadas por prioridad
static void ListarTareas(List<Tarea> tareas)
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        return;
    }
    var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
    Console.WriteLine("N.º  Prioridad  Estado       Tarea");
    for (int i = 0; i < ordenadas.Count; i++)
    {
        var t = ordenadas[i];
        string estado = t.Hecha ? "[hecha]" : "[pendiente]";
        Console.WriteLine($"{i + 1,-4} {t.Prioridad,-10} {estado,-12} {t.Nombre}");
    }
}

// Opción 3: marcar como hecha
static void MarcarComoHecha(List<Tarea> tareas)
{
    var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
    Console.Write("Número de la tarea a marcar como hecha: ");
    if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > ordenadas.Count)
    {
        Console.WriteLine("Número no válido. Use la opción 2 para ver la lista.");
        return;
    }
    var tarea = ordenadas[numero - 1];
    if (tarea.Hecha)
    {
        Console.WriteLine($"La tarea \"{tarea.Nombre}\" ya estaba marcada como hecha.");
        return;
    }
    tarea.Hecha = true;
    Console.WriteLine($"Tarea \"{tarea.Nombre}\" marcada como hecha.");
}

// Opción 4: eliminar tarea
static void EliminarTarea(List<Tarea> tareas)
{
    var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
    Console.Write("Número de la tarea a eliminar: ");
    if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > ordenadas.Count)
    {
        Console.WriteLine("Número no válido. Use la opción 2 para ver la lista.");
        return;
    }
    var tarea = ordenadas[numero - 1];
    Console.Write($"¿Eliminar \"{tarea.Nombre}\"? (s/n): ");
    if ((Console.ReadLine() ?? "").Trim().ToLower() != "s")
    {
        Console.WriteLine("Eliminación cancelada.");
        return;
    }
    tareas.Remove(tarea);
    Console.WriteLine($"Tarea \"{tarea.Nombre}\" eliminada.");
}

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}