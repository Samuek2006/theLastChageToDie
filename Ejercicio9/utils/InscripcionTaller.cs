public class InscripcionTaller
{
    public Participante Participante { get; set; }
    public Taller Taller { get; set; }

    public InscripcionTaller(Participante participante, Taller taller)
    {
        Participante = participante;
        Taller = taller;
    }
}