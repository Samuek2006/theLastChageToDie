using System;

public class Participante
{
    public string Documento { get; set; }
    public string NombreCompleto { get; set; }
    public string Email { get; set; }
    public bool EsVip { get; set; }

    public Participante(string documento, string nombreCompleto, string email, bool esVip)
    {
        Documento = documento;
        NombreCompleto = nombreCompleto;
        Email = email.Trim().ToLower();
        EsVip = esVip;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Participante other) return false;

        return Documento == other.Documento ||
            Email == other.Email;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Documento, Email);
    }
}