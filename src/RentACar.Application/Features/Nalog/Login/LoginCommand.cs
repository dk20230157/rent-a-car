using MediatR;
using RentACar.Application.Dtos.Nalog;

namespace RentACar.Application.Features.Nalog.Login;

/// <summary>Prijava email-om i lozinkom; vraća JWT.</summary>
public record LoginCommand(string Email, string Lozinka) : IRequest<TokenDto>;
