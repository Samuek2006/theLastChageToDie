/* Números repetidos y únicos */

using System;
using System.Collections.Generic;

public class Ejercicio23
{
    public static void Main(string[] args)
    {
        List<int> numeros = new List<int>();

        // Ingresar 12 números
        for (int i = 1; i <= 12; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            numeros.Add(numero);
        }

        // Mostrar todos los números
        Console.WriteLine("\nNúmeros ingresados:");
        foreach (var numero in numeros)
        {
            Console.WriteLine(numero);
        }

        // Crear HashSet (valores únicos)
        HashSet<int> numerosUnicos = new HashSet<int>(numeros);

        Console.WriteLine($"\nCantidad de números únicos: {numerosUnicos.Count}");
    }
}