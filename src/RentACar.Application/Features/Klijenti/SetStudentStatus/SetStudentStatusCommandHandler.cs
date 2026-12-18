using MediatR;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Application.Common.Exceptions;

namespace RentACar.Application.Features.Klijenti.SetStudentStatus;

public class SetStudentStatusCommandHandler : IRequestHandler<SetStudentStatusCommand>
{
    private readonly IUnitOfWork _uow;

    public SetStudentStatusCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(SetStudentStatusCommand request, CancellationToken cancellationToken)
    {
        var klijent = await _uow.Klijenti.GetByIdAsync(request.KlijentId, cancellationToken)
            ?? throw new NotFoundException("Klijent", request.KlijentId);

        klijent.JeStudent = request.JeStudent;

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
