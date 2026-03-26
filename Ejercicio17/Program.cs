/* Lista de nombres y búsqueda */

using System;
using System.Collections.Generic;

public class Ejercicio17
{
    public static void Main(string[] args)
    {
        List<string> nombres = new List<string>();

        // Ingresar 5 nombres
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Ingrese nombre {i}: ");
            string nombre = Console.ReadLine() ?? "";
            nombres.Add(nombre);
        }

        // Buscar nombre
        Console.Write("\nIngrese un nombre a buscar: ");
        string buscar = Console.ReadLine() ?? "";

        if (nombres.Contains(buscar))
            Console.WriteLine("El nombre existe en la lista.");
        else
            Console.WriteLine("El nombre no se encuentra en la lista.");
    }
}