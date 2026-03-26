/* Mayor y menor de una lista de números */

using System;
using System.Collections.Generic;

public class Ejercicio16
{
    public static void Main(string[] args)
    {
        List<int> numeros = new List<int>();

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            numeros.Add(numero);
        }

        int mayor = numeros[0];
        int menor = numeros[0];
        int suma = 0;

        foreach (int n in numeros)
        {
            if (n > mayor)
                mayor = n;

            if (n < menor)
                menor = n;

            suma += n;
        }

        double promedio = (double)suma / numeros.Count;

        Console.WriteLine($"\nMayor: {mayor}");
        Console.WriteLine($"Menor: {menor}");
        Console.WriteLine($"Promedio: {promedio}");
    }
}