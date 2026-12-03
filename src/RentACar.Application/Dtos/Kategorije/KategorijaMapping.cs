using RentACar.Domain.Entities;

namespace RentACar.Application.Dtos.Kategorije;

public static class KategorijaMapping
{
    public static KategorijaDto ToDto(this KategorijaVozila kategorija) =>
        new(kategorija.Id, kategorija.Naziv);

    public static IReadOnlyList<KategorijaDto> ToDto(this IEnumerable<KategorijaVozila> kategorije) =>
        kategorije.Select(ToDto).ToList();
}
