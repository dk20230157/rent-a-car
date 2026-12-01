namespace RentACar.Domain.Entities;

/// <summary>
/// M:N veza rezervacije i dodatne opreme. CenaPoDanu je cena opreme u trenutku rezervacije.
/// </summary>
public class RezervacijaOprema
{
    public int RezervacijaId { get; set; }
    public Rezervacija Rezervacija { get; set; } = null!;

    public int DodatnaOpremaId { get; set; }
    public DodatnaOprema DodatnaOprema { get; set; } = null!;

    public int Kolicina { get; set; }
    public decimal CenaPoDanu { get; set; }
}
