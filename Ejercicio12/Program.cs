/* Números pares del 1 al 100 */

using System;

public class Ejercicio12
{
    public static void Main(string[] args)
    {
        int contador = 0;

        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
                contador++;
            }
        }

        Console.WriteLine($"\nCantidad de números pares: {contador}");
    }
}