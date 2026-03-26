/* Generar permutaciones de una cadena */

using System;

public class Ejercicio6
{
    public static void Main(string[] args)
    {
        Permutaciones("abc");
    }

    static void Permutaciones(string texto)
    {
        char[] arr = texto.ToCharArray();
        Generar(arr, 0);
    }

    static void Generar(char[] arr, int index)
    {
        if (index == arr.Length)
        {
            Console.WriteLine(new string(arr));
            return;
        }

        for (int i = index; i < arr.Length; i++)
        {
            (arr[index], arr[i]) = (arr[i], arr[index]);
            Generar(arr, index + 1);
            (arr[index], arr[i]) = (arr[i], arr[index]);
        }
    }
}