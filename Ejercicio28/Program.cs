/* Lista de compras con menú */

using System;
using System.Collections.Generic;

public class Ejercicio28
{
    public static void Main(string[] args)
    {
        List<string> productos = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Eliminar producto");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out opcion))
            {
                Console.WriteLine("Entrada inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese nombre del producto: ");
                    string producto = Console.ReadLine() ?? "";
                    productos.Add(producto);
                    Console.WriteLine("Producto agregado.");
                    break;

                case 2:
                    Console.WriteLine("\nLista de productos:");
                    foreach (var p in productos)
                    {
                        Console.WriteLine($"- {p}");
                    }
                    break;

                case 3:
                    Console.Write("Ingrese el producto a eliminar: ");
                    string eliminar = Console.ReadLine() ?? "";

                    if (productos.Remove(eliminar))
                        Console.WriteLine("Producto eliminado.");
                    else
                        Console.WriteLine("El producto no existe.");
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }
}