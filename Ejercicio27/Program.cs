/* Control de acceso con HashSet */

using System;
using System.Collections.Generic;

public class Ejercicio27
{
    public static void Main(string[] args)
    {
        HashSet<string> codigos = new HashSet<string>();

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese código {i}: ");
            string codigo = (Console.ReadLine() ?? "").Trim();

            if (codigos.Add(codigo))
                Console.WriteLine("Código registrado correctamente.");
            else
                Console.WriteLine("El código ya fue registrado.");
        }

        Console.WriteLine("\nCódigos registrados:");
        foreach (var codigo in codigos)
        {
            Console.WriteLine($"- {codigo}");
        }
    }
}