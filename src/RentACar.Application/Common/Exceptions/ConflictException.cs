namespace RentACar.Application.Common.Exceptions;

/// <summary>
/// Zahtev je ispravan, ali je u sukobu sa trenutnim stanjem u bazi
/// (preklapanje, nedostupna oprema, brisanje sa vezama, duplikat). API ga kasnije pretvara u 409.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
