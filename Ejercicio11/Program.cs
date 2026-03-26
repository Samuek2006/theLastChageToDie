using System;
using System.Collections.Generic;

public class Ejercicio11
{
    public static void Main(string[] args)
    {
        HashSet<Estudiante> estudiantes = new HashSet<Estudiante>();

        while (true)
        {
            Console.Write("Ingrese código (o 'salir'): ");
            string codigo = Console.ReadLine() ?? "";

            if (codigo.ToLower() == "salir")
                break;

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine() ?? "";

            Estudiante estudiante = new Estudiante(codigo, nombre);

            if (estudiantes.Add(estudiante))
                Console.WriteLine("Estudiante agregado correctamente.\n");
            else
                Console.WriteLine("El estudiante ya está registrado.\n");
        }

        Console.WriteLine("Estudiantes registrados:");
        foreach (var e in estudiantes)
        {
            Console.WriteLine($"- Código: {e.Codigo} | Nombre: {e.Nombre}");
        }
    }
}