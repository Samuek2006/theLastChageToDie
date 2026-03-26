/* Inventario simple con ArrayList */

using System;
using System.Collections;

public class Ejercicio24
{
    public static void Main(string[] args)
    {
        ArrayList productos = new ArrayList();

        // Ingresar productos
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Ingrese producto {i}: ");
            string producto = Console.ReadLine() ?? "";
            productos.Add(producto);
        }

        // Mostrar productos
        Console.WriteLine("\nProductos registrados:");
        foreach (var producto in productos)
        {
            Console.WriteLine(producto);
        }
    }
}