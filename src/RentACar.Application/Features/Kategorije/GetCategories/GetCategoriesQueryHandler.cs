using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Kategorije.GetCategories;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<KategorijaVozila>>
{
    private readonly IUnitOfWork _uow;

    public GetCategoriesQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlyList<KategorijaVozila>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) =>
        _uow.KategorijeVozila.GetAllAsync(cancellationToken);
}
