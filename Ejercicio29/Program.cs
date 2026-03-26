/* Detectar duplicados en nombres */

using System;
using System.Collections.Generic;

public class Ejercicio29
{
    public static void Main(string[] args)
    {
        List<string> nombres = new List<string>();

        // Ingresar 10 nombres
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese nombre {i}: ");
            string nombre = (Console.ReadLine() ?? "").Trim().ToLower();
            nombres.Add(nombre);
        }

        HashSet<string> vistos = new HashSet<string>();
        HashSet<string> duplicados = new HashSet<string>();

        foreach (string nombre in nombres)
        {
            if (!vistos.Add(nombre))
            {
                duplicados.Add(nombre);
            }
        }

        // Mostrar duplicados
        Console.WriteLine("\nNombres duplicados:");
        foreach (string nombre in duplicados)
        {
            Console.WriteLine($"- {nombre}");
        }
    }
}