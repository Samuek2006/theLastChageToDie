/* Palabras únicas con HashSet */

using System;
using System.Collections.Generic;

public class Ejercicio21
{
    public static void Main(string[] args)
    {
        HashSet<string> palabras = new HashSet<string>();

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Ingrese palabra {i}: ");
            string palabra = (Console.ReadLine() ?? "").Trim().ToLower();

            palabras.Add(palabra);
        }

        Console.WriteLine($"\nCantidad de palabras únicas: {palabras.Count}");

        Console.WriteLine("Palabras únicas:");
        foreach (var palabra in palabras)
        {
            Console.WriteLine($"- {palabra}");
        }
    }
}