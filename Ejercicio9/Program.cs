using System;
using System.Collections.Generic;

public class Ejercicio9
{
    public static void Main(string[] args)
    {
        var preregistrados = new HashSet<Participante>();
        var registroManual = new HashSet<Participante>();
        var invitadosVip = new HashSet<Participante>();
        var listaNegra = new HashSet<Participante>();
        var asistentesReales = new HashSet<Participante>();
        var inscripciones = new HashSet<InscripcionTaller>();

        var duplicados = new List<string>();
        var rechazados = new List<string>();

        // 🔹 Datos (incluye duplicados)
        var participanteAna1 = new Participante("123", "Ana Torres", "ana@gmail.com", false);
        var participanteAna2 = new Participante("123", "Ana T.", "anatorres@gmail.com", false);

        var participanteLuis1 = new Participante("999", "Luis Díaz", "lDiaz@correo.com", false);
        var participanteLuis2 = new Participante("888", "Luis D.", "ldiaz@correo.com", false);

        var participanteCarlos = new Participante("7788", "Carlos Ruiz", "carlos@correo.com", false);
        var participanteLaura = new Participante("1122", "Laura Pérez", "laura@correo.com", false);

        Funciones.AgregarParticipante(preregistrados, participanteAna1, duplicados);
        Funciones.AgregarParticipante(preregistrados, participanteAna2, duplicados);

        Funciones.AgregarParticipante(registroManual, participanteLuis1, duplicados);
        Funciones.AgregarParticipante(registroManual, participanteLuis2, duplicados);

        invitadosVip.Add(participanteLaura);

        listaNegra.Add(participanteCarlos);

        asistentesReales.Add(participanteAna1);
        asistentesReales.Add(participanteCarlos);
        asistentesReales.Add(participanteLuis1);

        // Talleres
        var tallerMicro = new Taller("Microservicios Avanzados", new TimeOnly(9, 0), new TimeOnly(11, 0), 1);
        var tallerDocker = new Taller("Docker Pro", new TimeOnly(10, 0), new TimeOnly(12, 0), 1);

        var autorizados = new HashSet<Participante>(preregistrados);
        autorizados.UnionWith(registroManual);
        autorizados.UnionWith(invitadosVip);
        autorizados.ExceptWith(listaNegra);

        var noAutorizados = new HashSet<Participante>(asistentesReales);
        noAutorizados.ExceptWith(autorizados);

        var ausentes = new HashSet<Participante>(autorizados);
        ausentes.ExceptWith(asistentesReales);

        Funciones.IntentarInscripcion(participanteAna1, tallerMicro, inscripciones, autorizados, rechazados);
        Funciones.IntentarInscripcion(participanteAna1, tallerDocker, inscripciones, autorizados, rechazados);
        Funciones.IntentarInscripcion(participanteLuis1, tallerDocker, inscripciones, autorizados, rechazados);

        // REPORTE
        Console.WriteLine("===== REPORTE FINAL =====");
        Console.WriteLine($"Preregistrados: {preregistrados.Count}");
        Console.WriteLine($"Registro manual: {registroManual.Count}");
        Console.WriteLine($"Invitados VIP: {invitadosVip.Count}");
        Console.WriteLine($"Lista negra: {listaNegra.Count}");
        Console.WriteLine($"Autorizados finales: {autorizados.Count}");
        Console.WriteLine($"Asistentes reales: {asistentesReales.Count}");

        Console.WriteLine("\nNo autorizados:");
        foreach (var p in noAutorizados)
            Console.WriteLine($"- {p.NombreCompleto} | DOC: {p.Documento} | EMAIL: {p.Email}");

        Console.WriteLine("\nAutorizados ausentes:");
        foreach (var p in ausentes)
            Console.WriteLine($"- {p.NombreCompleto} | DOC: {p.Documento} | EMAIL: {p.Email}");

        Console.WriteLine("\nInscripciones rechazadas:");
        foreach (var r in rechazados)
            Console.WriteLine($"- {r}");

        Console.WriteLine("\nDuplicados detectados en carga:");
        foreach (var d in duplicados)
            Console.WriteLine($"- {d}");
    }
}