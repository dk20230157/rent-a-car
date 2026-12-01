namespace RentACar.Domain.Entities;

public class DodatnaOprema
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public decimal CenaPoDanu { get; set; }
    public int UkupnoKomada { get; set; }

    public ICollection<RezervacijaOprema> Rezervacije { get; set; } = new List<RezervacijaOprema>();
}
