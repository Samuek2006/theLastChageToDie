/* GENERADOR DE CONTRASEÑAS */

using System;

public class Ejercicio3
{
    public static void Main(string[] args)
    {
        string mayusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string minusculas = "abcdefghijklmnopqrstuvwxyz";
        string numeros = "0123456789";
        string especiales = "!@#$%&*?+=-/";

        string todos = mayusculas + minusculas + numeros + especiales;

        Random rnd = new Random();

        string password = "";

        // Generar longitud aleatoria (15 a 87)
        int longitud = rnd.Next(15, 88);

        // Aqui se asegura de que cumpla reglas
        password += mayusculas[rnd.Next(mayusculas.Length)];
        password += minusculas[rnd.Next(minusculas.Length)];
        password += numeros[rnd.Next(numeros.Length)];
        password += especiales[rnd.Next(especiales.Length)];

        // Completar hasta la longitud generada
        for (int i = 4; i < longitud; i++)
        {
            password += todos[rnd.Next(todos.Length)];
        }

        Console.WriteLine("Contraseña generada:");
        Console.WriteLine(password);
    }
}