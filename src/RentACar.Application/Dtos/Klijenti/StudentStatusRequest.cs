using RentACar.Application.Features.Klijenti.SetStudentStatus;

namespace RentACar.Application.Dtos.Klijenti;

public record StudentStatusRequest(bool JeStudent)
{
    public SetStudentStatusCommand ToCommand(string klijentId) => new(klijentId, JeStudent);
}
