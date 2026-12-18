using RentACar.Domain.Entities;

namespace RentACar.Application.Dtos.Rezervacije;

public static class RezervacijaMapping
{
    public static RezervacijaDto ToDto(this Rezervacija rezervacija) =>
        new(
            rezervacija.Id,
            rezervacija.DatumOd,
            rezervacija.DatumDo,
            rezervacija.MestoPreuzimanja,
            rezervacija.UkupnaCena,
            DateTime.SpecifyKind(rezervacija.DatumKreiranja, DateTimeKind.Utc),
            rezervacija.VoziloId,
            $"{rezervacija.Vozilo.Marka} {rezervacija.Vozilo.Model}",
            rezervacija.Vozilo.Registracija,
            rezervacija.KlijentId,
            rezervacija.Klijent.ImePrezime,
            rezervacija.Oprema
                .Select(ro => new RezervacijaOpremaDto(
                    ro.DodatnaOpremaId, ro.DodatnaOprema.Naziv, ro.Kolicina, ro.CenaPoDanu))
                .ToList());

    public static IReadOnlyList<RezervacijaDto> ToDto(this IEnumerable<Rezervacija> rezervacije) =>
        rezervacije.Select(ToDto).ToList();
}
