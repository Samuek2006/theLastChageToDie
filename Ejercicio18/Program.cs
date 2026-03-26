/* Eliminar números impares de una lista*/

using System;
using System.Collections.Generic;

public class Ejercicio18

{
    public static void Main(string[] args)
    {
        List<int> numeros = new List<int>();

        // Ingresar 10 números
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            numeros.Add(numero);
        }

        // Nueva lista sin impares (solo pares)
        List<int> pares = new List<int>();

        foreach (int n in numeros)
        {
            if (n % 2 == 0)
            {
                pares.Add(n);
            }
        }

        // Mostrar lista resultante
        Console.WriteLine("\nLista sin números impares:");
        foreach (int n in pares)
        {
            Console.WriteLine(n);
        }
    }
}