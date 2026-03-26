using System;

public class Taller
{
    public string Nombre { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public int Capacidad { get; set; }
    public int Inscritos { get; set; }

    public Taller(string nombre, TimeOnly inicio, TimeOnly fin, int capacidad)
    {
        Nombre = nombre;
        HoraInicio = inicio;
        HoraFin = fin;
        Capacidad = capacidad;
        Inscritos = 0;
    }
}