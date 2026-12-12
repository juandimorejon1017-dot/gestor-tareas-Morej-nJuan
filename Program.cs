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

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}