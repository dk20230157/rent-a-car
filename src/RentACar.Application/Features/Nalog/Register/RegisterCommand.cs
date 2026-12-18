using MediatR;

namespace RentACar.Application.Features.Nalog.Register;

public record RegisterCommand(string Email, string Lozinka, string ImePrezime) : IRequest<string>;
