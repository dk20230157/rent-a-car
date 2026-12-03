using RentACar.Domain.Entities;

namespace RentACar.Application.Dtos.Oprema;

public static class OpremaMapping
{
    public static OpremaDto ToDto(this DodatnaOprema oprema) =>
        new(oprema.Id, oprema.Naziv, oprema.CenaPoDanu, oprema.UkupnoKomada);

    public static IReadOnlyList<OpremaDto> ToDto(this IEnumerable<DodatnaOprema> oprema) =>
        oprema.Select(ToDto).ToList();
}
