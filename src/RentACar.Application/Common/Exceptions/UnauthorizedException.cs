namespace RentACar.Application.Common.Exceptions;

/// <summary>Neuspešna prijava (pogrešan email ili lozinka). API ga pretvara u 401.</summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
