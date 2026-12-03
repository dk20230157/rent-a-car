using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Kategorije.GetCategoryById;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, KategorijaVozila>
{
    private readonly IUnitOfWork _uow;

    public GetCategoryByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<KategorijaVozila> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken) =>
        await _uow.KategorijeVozila.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Kategorija", request.Id);
}
