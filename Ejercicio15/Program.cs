/* Contador de positivos, negativos y ceros  */

using System;

public class Ejercicio15
{
    public static void Main(string[] args)
    {
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese número {i}: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");

            if (numero > 0)
                positivos++;
            else if (numero < 0)
                negativos++;
            else
                ceros++;
        }

        Console.WriteLine($"\nPositivos: {positivos}");
        Console.WriteLine($"Negativos: {negativos}");
        Console.WriteLine($"Ceros: {ceros}");
    }
}