/* Gestión de edades*/

using System;
using System.Collections.Generic;

public class Ejercicio30
{
    public static void Main(string[] args)
    {
        List<int> edades = new List<int>();

        while (true)
        {
            Console.Write("Ingrese una edad (-1 para terminar): ");
            int edad = int.Parse(Console.ReadLine() ?? "0");

            if (edad == -1)
                break;

            edades.Add(edad);
        }

        int suma = 0;
        int mayores = 0;
        int menores = 0;

        foreach (int edad in edades)
        {
            suma += edad;

            if (edad >= 18)
                mayores++;
            else
                menores++;
        }

        double promedio = edades.Count > 0 ? (double)suma / edades.Count : 0;

        // Resultados
        Console.WriteLine($"\nCantidad de edades: {edades.Count}");
        Console.WriteLine($"Promedio: {promedio}");
        Console.WriteLine($"Mayores de edad: {mayores}");
        Console.WriteLine($"Menores de edad: {menores}");
    }
}