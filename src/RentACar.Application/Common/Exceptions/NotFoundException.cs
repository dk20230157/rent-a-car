namespace RentACar.Application.Common.Exceptions;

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
