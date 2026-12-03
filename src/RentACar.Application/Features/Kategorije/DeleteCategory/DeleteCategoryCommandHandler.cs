using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;

namespace RentACar.Application.Features.Kategorije.DeleteCategory;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand>
{
    private readonly IUnitOfWork _uow;

    public DeleteCategoryCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var kategorija = await _uow.KategorijeVozila.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Kategorija", request.Id);

        // Pravilo 6: kategorija koja ima vozila ne može da se obriše.
        if (await _uow.KategorijeVozila.HasVozilaAsync(request.Id, cancellationToken))
        {
            throw new ConflictException($"Kategorija '{kategorija.Naziv}' ima vozila i ne može da se obriše.");
        }

        _uow.KategorijeVozila.Remove(kategorija);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
