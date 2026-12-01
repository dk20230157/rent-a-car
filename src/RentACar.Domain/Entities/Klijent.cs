namespace RentACar.Domain.Entities;

/// <summary>
/// Klijent je vezan 1:1 za Identity korisnika: Id je isti kao Id korisnika u AspNetUsers.
/// </summary>
public class Klijent
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ImePrezime { get; set; } = string.Empty;

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
