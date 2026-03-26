/* EJERCICIO 31 - CONSOLIDADOR DE NUMEROS */

using System;
using System.Collections.Generic;

public class Ejercicio31
{
    public static void Main(string[] args)
    {
        List<int> lista1 = new List<int>();
        List<int> lista2 = new List<int>();

        // Ingresar lista 1
        Console.WriteLine("Lista 1:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            lista1.Add(numero);
        }

        // Ingresar lista 2
        Console.WriteLine("\nLista 2:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            lista2.Add(numero);
        }

        // Mostrar listas
        Console.WriteLine("\nLista 1:");
        foreach (int numero in lista1)
            Console.WriteLine(numero);

        Console.WriteLine("\nLista 2:");
        foreach (int numero in lista2)
            Console.WriteLine(numero);

        // Valores únicos
        HashSet<int> unicos = new HashSet<int>(lista1);
        unicos.UnionWith(lista2);

        Console.WriteLine("\nValores únicos:");
        foreach (int numero in unicos)
            Console.WriteLine(numero);

        // Repetidos entre ambas listas
        HashSet<int> repetidos = new HashSet<int>(lista1);
        repetidos.IntersectWith(lista2);

        Console.WriteLine($"\nCantidad de números repetidos: {repetidos.Count}");
    }
}