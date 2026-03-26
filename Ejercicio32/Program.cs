/* Sistema de optimización de rutas para entrega de paquetes uttilizando DIJKSTRA*/

using System;
using System.Collections.Generic;

public class Ejercicio32
{
    public string Nombre { get; set; }
    public Dictionary<Nodo, int> Vecinos { get; set; }

    public Nodo(string nombre)
    {
        Nombre = nombre;
        Vecinos = new Dictionary<Nodo, int>();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Crear nodos
        Nodo A = new Nodo("A");
        Nodo B = new Nodo("B");
        Nodo C = new Nodo("C");
        Nodo D = new Nodo("D");
        Nodo E = new Nodo("E");
        Nodo F = new Nodo("F");

        // Definir conexiones (GRAFO DIRIGIDO)
        A.Vecinos.Add(B, 4);
        A.Vecinos.Add(C, 2);

        B.Vecinos.Add(D, 5);

        C.Vecinos.Add(B, 1);
        C.Vecinos.Add(D, 8);
        C.Vecinos.Add(E, 10);

        D.Vecinos.Add(E, 2);
        D.Vecinos.Add(F, 6);

        E.Vecinos.Add(F, 3);

        // Lista de nodos
        List<Nodo> nodos = new List<Nodo> { A, B, C, D, E, F };

        // Entrada de usuario
        Console.Write("Punto de recogida: ");
        string inicioInput = (Console.ReadLine() ?? "").Trim().ToUpper();

        Console.Write("Punto de entrega: ");
        string destinoInput = (Console.ReadLine() ?? "").Trim().ToUpper();

        Nodo inicio = nodos.Find(n => n.Nombre == inicioInput);
        Nodo destino = nodos.Find(n => n.Nombre == destinoInput);

        if (inicio == null || destino == null)
        {
            Console.WriteLine("Punto inválido.");
            return;
        }

        var (ruta, costo) = Dijkstra(nodos, inicio, destino);

        if (ruta.Count == 0)
        {
            Console.WriteLine("No existe ruta entre los puntos indicados.");
        }
        else
        {
            Console.WriteLine($"\nRuta de menor consumo: {string.Join(" -> ", ruta)}");
            Console.WriteLine($"Consumo total estimado: {costo}");
        }
    }

    static (List<string>, int) Dijkstra(List<Nodo> nodos, Nodo inicio, Nodo destino)
    {
        var distancias = new Dictionary<Nodo, int>();
        var anteriores = new Dictionary<Nodo, Nodo>();
        var visitados = new HashSet<Nodo>();

        // Inicializar distancias
        foreach (var nodo in nodos)
        {
            distancias[nodo] = int.MaxValue;
        }

        distancias[inicio] = 0;

        while (visitados.Count < nodos.Count)
        {
            Nodo actual = null;
            int menor = int.MaxValue;

            // Encontrar nodo no visitado con menor distancia
            foreach (var nodo in nodos)
            {
                if (!visitados.Contains(nodo) && distancias[nodo] < menor)
                {
                    menor = distancias[nodo];
                    actual = nodo;
                }
            }

            if (actual == null)
                break;

            visitados.Add(actual);

            // Relajación de aristas
            foreach (var vecino in actual.Vecinos)
            {
                int nuevaDistancia = distancias[actual] + vecino.Value;

                if (nuevaDistancia < distancias[vecino.Key])
                {
                    distancias[vecino.Key] = nuevaDistancia;
                    anteriores[vecino.Key] = actual;
                }
            }
        }

        //  Reconstrucción de ruta
        var ruta = new List<string>();
        Nodo actualNodo = destino;

        if (!anteriores.ContainsKey(destino) && inicio != destino)
            return (new List<string>(), 0);

        while (actualNodo != null)
        {
            ruta.Insert(0, actualNodo.Nombre);
            anteriores.TryGetValue(actualNodo, out actualNodo);
        }

        return (ruta, distancias[destino]);
    }
}