using MediatR;
using RentACar.Application.Abstractions.Identity;
using RentACar.Application.Common.Exceptions;
using RentACar.Application.Dtos.Nalog;

namespace RentACar.Application.Features.Nalog.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, TokenDto>
{
    private readonly IIdentityService _identity;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IIdentityService identity, ITokenService tokenService)
    {
        _identity = identity;
        _tokenService = tokenService;
    }

    public async Task<TokenDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Ista poruka i za nepostojeći email i za pogrešnu lozinku: odgovor ne otkriva koji nalozi postoje.
        var korisnik = await _identity.ProveriLozinkuAsync(request.Email, request.Lozinka, cancellationToken)
            ?? throw new UnauthorizedException("Pogrešan email ili lozinka.");

        var token = _tokenService.KreirajToken(korisnik);

        return new TokenDto(token.Token, token.IsticeU, korisnik.Id, korisnik.Email, korisnik.Uloge);
    }
}
