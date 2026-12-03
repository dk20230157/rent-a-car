using RentACar.Application.Features.Kategorije.CreateCategory;

namespace RentACar.Application.Dtos.Kategorije;

/// <summary>Telo zahteva POST /api/kategorije.</summary>
public record CreateKategorijaRequest(string Naziv)
{
    public CreateCategoryCommand ToCommand() => new(Naziv);
}
