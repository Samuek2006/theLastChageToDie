/* Detectar números repetidos en un arreglo */

using System;

public static class Ejercicio2
{
    public static void Main(string[] args)
    {
        Ejecutar();
    }

    public static void Ejecutar()
    {
        int[] nums = { 10, 3, 5, 3, 10 };

        var vistos = new HashSet<int>();
        var repetidos = new HashSet<int>();

        foreach (var n in nums)
            if (!vistos.Add(n))
                repetidos.Add(n);

        Console.WriteLine(string.Join(", ", repetidos));
    }
}