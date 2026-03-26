/* Filtrar múltiplos de 3 en una lista */

using System;
using System.Collections.Generic;

public class Ejercicio26
{
    public static void Main(string[] args)
    {
        List<int> numeros = new List<int>();

        // Ingresar 15 números
        for (int i = 1; i <= 15; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            numeros.Add(numero);
        }

        // Lista de múltiplos de 3
        List<int> multiplosDeTres = new List<int>();

        foreach (int numero in numeros)
        {
            if (numero % 3 == 0)
            {
                multiplosDeTres.Add(numero);
            }
        }

        // Mostrar listas
        Console.WriteLine("\nLista original:");
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }

        Console.WriteLine("\nMúltiplos de 3:");
        foreach (int numero in multiplosDeTres)
        {
            Console.WriteLine(numero);
        }
    }
}