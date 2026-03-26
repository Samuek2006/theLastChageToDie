/* Menú básico con estructuras de control */

using System;

public class Ejercicio20
{
    public static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENÚ ---");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar fecha actual");
            Console.WriteLine("3. Calcular cuadrado");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out opcion))
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Hola, bienvenido al sistema.");
                    break;

                case 2:
                    Console.WriteLine($"Fecha actual: {DateTime.Now:yyyy-MM-dd}");
                    break;

                case 3:
                    Console.Write("Ingrese un número: ");
                    string numeroInput = Console.ReadLine() ?? "";

                    if (int.TryParse(numeroInput, out int num))
                    {
                        Console.WriteLine($"Cuadrado: {num * num}");
                    }
                    else
                    {
                        Console.WriteLine("Entrada inválida. Debe ingresar un número.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }
}