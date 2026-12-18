namespace RentACar.Domain.Entities;

public class Rezervacija
{
    public int Id { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public string MestoPreuzimanja { get; set; } = string.Empty;
    public decimal UkupnaCena { get; set; }
    public DateTime DatumKreiranja { get; set; }

    public int VoziloId { get; set; }
    public Vozilo Vozilo { get; set; } = null!;

    public string KlijentId { get; set; } = string.Empty;
    public Klijent Klijent { get; set; } = null!;

    public ICollection<RezervacijaOprema> Oprema { get; set; } = new List<RezervacijaOprema>();
}
