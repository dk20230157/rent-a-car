using RentACar.Application.Features.Nalog.Login;

namespace RentACar.Application.Dtos.Nalog;

public record PrijavaRequest(string Email, string Lozinka)
{
    public LoginCommand ToCommand() => new(Email, Lozinka);
}
