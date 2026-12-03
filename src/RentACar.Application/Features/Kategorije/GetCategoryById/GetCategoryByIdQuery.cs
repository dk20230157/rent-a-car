using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Kategorije.GetCategoryById;

public record GetCategoryByIdQuery(int Id) : IRequest<KategorijaVozila>;
