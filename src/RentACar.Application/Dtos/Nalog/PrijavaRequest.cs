using RentACar.Application.Features.Nalog.Login;

namespace RentACar.Application.Dtos.Nalog;

/// <summary>Telo zahteva POST /api/nalog/prijava.</summary>
public record PrijavaRequest(string Email, string Lozinka)
{
    public LoginCommand ToCommand() => new(Email, Lozinka);
}
