namespace RentACar.Domain.Entities;

public class KategorijaVozila
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;

    public ICollection<Vozilo> Vozila { get; set; } = new List<Vozilo>();
}
