using System.Collections.Generic;

public static class Funciones
{
    public static bool HayCruce(Taller a, Taller b)
    {
        return a.HoraInicio < b.HoraFin && b.HoraInicio < a.HoraFin;
    }

    public static void AgregarParticipante(
        HashSet<Participante> set,
        Participante participante,
        List<string> duplicados)
    {
        if (!set.Add(participante))
        {
            duplicados.Add($"Documento repetido: {participante.Documento}");
            duplicados.Add($"Email repetido: {participante.Email}");
        }
    }

    public static void IntentarInscripcion(
        Participante participante,
        Taller taller,
        HashSet<InscripcionTaller> inscripciones,
        HashSet<Participante> autorizados,
        List<string> rechazados)
    {
        if (!autorizados.Contains(participante))
        {
            rechazados.Add($"{participante.NombreCompleto} -> {taller.Nombre} | Motivo: no autorizado");
            return;
        }

        if (taller.Inscritos >= taller.Capacidad)
        {
            rechazados.Add($"{participante.NombreCompleto} -> {taller.Nombre} | Motivo: sin cupo");
            return;
        }

        foreach (var ins in inscripciones)
        {
            if (ins.Participante.Equals(participante) && HayCruce(ins.Taller, taller))
            {
                rechazados.Add($"{participante.NombreCompleto} -> {taller.Nombre} | Motivo: cruce de horario");
                return;
            }
        }

        inscripciones.Add(new InscripcionTaller(participante, taller));
        taller.Inscritos++;
    }
}