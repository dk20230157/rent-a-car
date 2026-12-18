namespace RentACar.Domain.Entities;

public class Klijent
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ImePrezime { get; set; } = string.Empty;

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
