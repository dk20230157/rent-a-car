namespace RentACar.Application.Common.Validation;

/// <summary>Zajedničke poruke validatora.</summary>
internal static class Poruke
{
    public const string Obavezno = "Polje '{PropertyPath}' je obavezno.";
    public const string NajviseZnakova = "Polje '{PropertyPath}' može imati najviše {MaxLength} znakova.";
    public const string VeceOdNule = "Polje '{PropertyPath}' mora biti veće od 0.";
    public const string Iznos = "Polje '{PropertyPath}' može imati najviše 8 cifara pre i 2 posle decimalnog zareza.";
    public const string NeispravanId = "Polje '{PropertyPath}' mora biti pozitivan Id.";
}
