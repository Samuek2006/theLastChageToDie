/* Determinar si dos palabras son anagramas */

/* ANAGRAMAS */

using System;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine($"EsAnagrama(\"amor\", \"roma\") -> {Formato(EsAnagrama("amor", "roma"))}");
        Console.WriteLine($"EsAnagrama(\"rota\", \"otra\") -> {Formato(EsAnagrama("rota", "otra"))}");
        Console.WriteLine($"EsAnagrama(\"otra\", \"otra\") -> {Formato(EsAnagrama("otra", "otra"))}");
    }

    static bool EsAnagrama(string a, string b)
    {
        a = a.Replace(" ", "").ToLower();
        b = b.Replace(" ", "").ToLower();

        if (a == b || a.Length != b.Length)
            return false;

        return a.OrderBy(x => x).SequenceEqual(b.OrderBy(x => x));
    }

    static string Formato(bool valor)
    {
        return valor ? "true" : "false";
    }
}