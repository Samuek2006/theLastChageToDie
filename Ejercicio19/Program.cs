/*  Registro de notas y cálculo de promedio */

using System;
using System.Collections.Generic;

public class Ejercicio19
{
    public static void Main(string[] args)
    {
        List<double> notas = new List<double>();

        while (true)
        {
            Console.Write("Ingrese una nota (-1 para terminar): ");
            double nota = double.Parse(Console.ReadLine() ?? "0");

            if (nota == -1)
                break;

            notas.Add(nota);
        }

        double suma = 0;
        int mayoresIguales = 0;

        foreach (double n in notas)
        {
            suma += n;

            if (n >= 3.0)
                mayoresIguales++;
        }

        double promedio = notas.Count > 0 ? suma / notas.Count : 0;

        // Mostrar resultados
        Console.WriteLine("\nNotas ingresadas:");
        foreach (double n in notas)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine($"\nPromedio: {promedio}");
        Console.WriteLine($"Notas ≥ 3.0: {mayoresIguales}");
    }
}