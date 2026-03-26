/* Registro de correos sin repetidos */

using System;
using System.Collections.Generic;

public class Ejercicio22
{
    public static void Main(string[] args)
    {
        HashSet<string> correos = new HashSet<string>();

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir'): ");
            string entrada = Console.ReadLine() ?? "";

            if (entrada.ToLower() == "salir")
                break;

            string correo = entrada.Trim().ToLower();

            if (correos.Add(correo))
                Console.WriteLine("Correo registrado correctamente.");
            else
                Console.WriteLine("El correo ya existe.");
        }

        Console.WriteLine("\nCorreos registrados:");
        foreach (var correo in correos)
        {
            Console.WriteLine($"- {correo}");
        }
    }
}