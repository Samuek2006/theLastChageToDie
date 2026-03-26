/* FRECUENCIA DE CARACTERES */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

public class Ejercicio4
{
    public static void Main(string[] args)
    {
        Console.Write("Ingrese texto: ");
        string texto = Console.ReadLine() ?? "";

        texto = QuitarTildes(texto.ToLower());

        var conteo = new Dictionary<char, int>();

        foreach (char c in texto)
        {
            if (char.IsLetterOrDigit(c))
            {
                if (!conteo.ContainsKey(c))
                    conteo[c] = 0;

                conteo[c]++;
            }
        }

        foreach (var item in conteo.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{{ Car = '{item.Key}', Veces = {item.Value} }}");
        }
    }

    // Quitar tildes
    public static string QuitarTildes(string texto)
    {
        string normalizado = texto.Normalize(NormalizationForm.FormD);
        StringBuilder resultado = new StringBuilder();

        foreach (char c in normalizado)
        {
            if (Char.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                resultado.Append(c);
        }

        return resultado.ToString().Normalize(NormalizationForm.FormC);
    }
}