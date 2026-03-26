using System;

public class Estudiante
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }

    public Estudiante(string codigo, string nombre)
    {
        Codigo = codigo;
        Nombre = nombre;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Estudiante other) return false;
        return Codigo == other.Codigo;
    }

    public override int GetHashCode()
    {
        return Codigo.GetHashCode();
    }
}