/* SUBCONJUNTO CON SUMA */

using System;

public class Ejercicio5
{
    public static void Main(string[] args)
    {
        Console.WriteLine(ExisteSuma(new int[] { 3, 4, 2, 8, 7 }, 6));
        Console.WriteLine(ExisteSuma(new int[] { 3, 4, 2, 8, 7 }, 26));
        Console.WriteLine(ExisteSuma(new int[] { 4 }, 4));
    }

    static bool ExisteSuma(int[] nums, int objetivo)
    {
        return Buscar(nums, objetivo, 0);
    }

    static bool Buscar(int[] nums, int restante, int index)
    {
        if (restante == 0)
            return true;

        if (index >= nums.Length || restante < 0)
            return false;

        return Buscar(nums, restante - nums[index], index + 1)
            || Buscar(nums, restante, index + 1);
    }
}