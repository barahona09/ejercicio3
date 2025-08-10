using System;

class Libro
{
    // Atributos
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AñoPublicacion { get; set; }
    public string Editorial { get; set; }

    // Método para mostrar información
    public void MostrarDatos()
    {
        Console.WriteLine("\n--- Información del Libro ---");
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Autor: {Autor}");
        Console.WriteLine($"Año de Publicación: {AñoPublicacion}");
        Console.WriteLine($"Editorial: {Editorial}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Crear objeto Libro
        Libro miLibro = new Libro();

        // Solicitar datos al usuario
        Console.Write("Ingrese el título del libro: ");
        miLibro.Titulo = Console.ReadLine();

        Console.Write("Ingrese el autor del libro: ");
        miLibro.Autor = Console.ReadLine();

        Console.Write("Ingrese el año de publicación: ");
        miLibro.AñoPublicacion = int.Parse(Console.ReadLine());

        Console.Write("Ingrese la editorial: ");
        miLibro.Editorial = Console.ReadLine();

        // Mostrar información del libro
        miLibro.MostrarDatos();

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}

