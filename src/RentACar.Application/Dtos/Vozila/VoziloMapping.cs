using RentACar.Application.Features.Vozila;
using RentACar.Domain.Entities;

namespace RentACar.Application.Dtos.Vozila;

public static class VoziloMapping
{
    public static VoziloDto ToDto(this Vozilo vozilo) =>
        new(
            vozilo.Id,
            vozilo is Kombi ? TipVozila.Kombi : TipVozila.Automobil,
            vozilo.Marka,
            vozilo.Model,
            vozilo.Registracija,
            vozilo.DnevnaCena,
            vozilo.KategorijaVozilaId,
            vozilo.KategorijaVozila.Naziv,
            (vozilo as Automobil)?.BrojSedista,
            (vozilo as Kombi)?.Nosivost);

    public static IReadOnlyList<VoziloDto> ToDto(this IEnumerable<Vozilo> vozila) =>
        vozila.Select(ToDto).ToList();
}
