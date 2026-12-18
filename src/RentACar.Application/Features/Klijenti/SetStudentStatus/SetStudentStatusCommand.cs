using MediatR;

namespace RentACar.Application.Features.Klijenti.SetStudentStatus;

public record SetStudentStatusCommand(string KlijentId, bool JeStudent) : IRequest;
