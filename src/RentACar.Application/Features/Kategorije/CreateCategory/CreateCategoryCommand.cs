using MediatR;

namespace RentACar.Application.Features.Kategorije.CreateCategory;

public record CreateCategoryCommand(string Naziv) : IRequest<int>;
