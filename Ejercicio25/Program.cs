/* ArrayList con mezcla de tipos */

using System;
using System.Collections;

public class Ejercicio25
{
    public static void Main(string[] args)
    {
        ArrayList datos = new ArrayList();

        // Pedir datos al usuario
        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine() ?? "";
        datos.Add(nombre);

        Console.Write("Ingrese edad: ");
        int edad = int.Parse(Console.ReadLine() ?? "0");
        datos.Add(edad);

        Console.Write("Ingrese estatura: ");
        double estatura = double.Parse(Console.ReadLine() ?? "0");
        datos.Add(estatura);

        Console.Write("Ingrese estado (true/false): ");
        bool estado = bool.Parse(Console.ReadLine() ?? "false");
        datos.Add(estado);

        // Mostrar datos
        Console.WriteLine("\nDatos almacenados:");
        foreach (var dato in datos)
        {
            Console.WriteLine($"{dato} - Tipo: {dato.GetType()}");
        }
    }
}