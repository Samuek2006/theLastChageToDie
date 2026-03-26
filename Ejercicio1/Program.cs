/* Filtrar datos en consola */

using System;
using System.Collections.Generic;

public static class Ejercicio1
{
    public static void Main(string[] args)
    {
        Ejecutar();
    }

    public static void Ejecutar()
    {
        var filas = new List<string> { "Juan", "Pedro", "Sergio", "Samuel" };

        Console.Write("Buscar: ");
        string? input = Console.ReadLine();
        if (input == null) return;
        string texto = input.ToLower();

        foreach (var fila in filas)
        {
            if (fila.ToLower().Contains(texto))
                Console.WriteLine(fila);
        }
    }
}