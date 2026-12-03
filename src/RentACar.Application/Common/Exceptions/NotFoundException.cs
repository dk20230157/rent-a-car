namespace RentACar.Application.Common.Exceptions;

/// <summary>
/// Traženi podatak ne postoji (ili ga korisnik ne sme videti). Middleware u API-ju ga pretvara u 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string naziv, object kljuc)
        : base($"{naziv} sa ključem '{kljuc}' ne postoji.")
    {
    }
}
