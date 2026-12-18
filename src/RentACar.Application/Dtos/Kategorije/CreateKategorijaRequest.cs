using RentACar.Application.Features.Kategorije.CreateCategory;

namespace RentACar.Application.Dtos.Kategorije;

public record CreateKategorijaRequest(string Naziv)
{
    public CreateCategoryCommand ToCommand() => new(Naziv);
}
