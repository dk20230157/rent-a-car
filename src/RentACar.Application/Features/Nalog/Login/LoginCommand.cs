using MediatR;
using RentACar.Application.Dtos.Nalog;

namespace RentACar.Application.Features.Nalog.Login;

public record LoginCommand(string Email, string Lozinka) : IRequest<TokenDto>;
