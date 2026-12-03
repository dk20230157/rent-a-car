using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Kategorije.GetCategories;

public record GetCategoriesQuery : IRequest<IReadOnlyList<KategorijaVozila>>;
