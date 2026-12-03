using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Kategorije.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
{
    private readonly IUnitOfWork _uow;

    public CreateCategoryCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        if (await _uow.KategorijeVozila.ExistsByNazivAsync(request.Naziv, cancellationToken))
        {
            throw new ConflictException($"Kategorija '{request.Naziv}' već postoji.");
        }

        var kategorija = new KategorijaVozila { Naziv = request.Naziv };

        _uow.KategorijeVozila.Add(kategorija);
        await _uow.SaveChangesAsync(cancellationToken);

        return kategorija.Id;
    }
}
