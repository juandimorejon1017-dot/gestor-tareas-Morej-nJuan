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
        case "2":
            ListarTareas(tareas);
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

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}