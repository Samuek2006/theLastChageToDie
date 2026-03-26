/* Suma de números hasta que el usuario escriba 0 */

using System;

public class Ejercicio14
{
    public static void Main(string[] args)
    {
        int suma = 0;

        while (true)
        {
            Console.Write("Ingrese un número (0 para terminar): ");
            int numero = int.Parse(Console.ReadLine() ?? "0");

            if (numero == 0)
                break;

            suma += numero;
        }

        Console.WriteLine($"Suma total: {suma}");
    }
}