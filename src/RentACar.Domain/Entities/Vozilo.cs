namespace RentACar.Domain.Entities;

public abstract class Vozilo
{
    public int Id { get; set; }
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Registracija { get; set; } = string.Empty;
    public decimal DnevnaCena { get; set; }

    public int KategorijaVozilaId { get; set; }
    public KategorijaVozila KategorijaVozila { get; set; } = null!;

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
