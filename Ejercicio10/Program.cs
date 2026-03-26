/* Validar correos electrónicos sin duplicados usando HashSet */

using System;
using System.Collections.Generic;

public class Ejercicio10
{
    public static void Main(string[] args)
    {
        HashSet<string> correos = new HashSet<string>();

        while (true)
        {
            Console.Write("Ingrese un correo: ");
            string entrada = Console.ReadLine() ?? "";

            if (entrada.ToLower() == "salir")
                break;

            string correo = entrada.Trim().ToLower();

            if (correos.Add(correo))
                Console.WriteLine("Correo agregado correctamente.");
            else
                Console.WriteLine("El correo ya estaba registrado.");
        }

        // 🔥 SALIDA FINAL EXACTA
        Console.WriteLine("\nCorreos registrados:");
        foreach (var correo in correos)
        {
            Console.WriteLine($"- {correo}");
        }
    }
}