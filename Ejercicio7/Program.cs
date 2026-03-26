/* Verificar signos de agrupamiento equilibrados */

using System;
using System.Collections.Generic;

public class Ejercicio7
{
    public static void Main(string[] args)
    {
        Console.WriteLine(SimbEquilibrados("[1+x+3*(y-5)]"));
        Console.WriteLine(SimbEquilibrados("[1+x)"));
        Console.WriteLine(SimbEquilibrados("}1+x"));
    }

    static int SimbEquilibrados(string exp)
    {
        Stack<char> pila = new Stack<char>();

        for (int i = 0; i < exp.Length; i++)
        {
            char c = exp[i];

            if (c == '(' || c == '[' || c == '{')
            {
                pila.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (pila.Count == 0)
                    return i;

                char top = pila.Pop();

                if (!EsPar(top, c))
                    return i;
            }
        }

        return pila.Count == 0 ? -1 : exp.Length;
    }

    static bool EsPar(char a, char b)
    {
        return (a == '(' && b == ')') ||
            (a == '[' && b == ']') ||
            (a == '{' && b == '}');
    }
}