using RentACar.Application.Features.Nalog.Register;

namespace RentACar.Application.Dtos.Nalog;

public record RegistracijaRequest(string Email, string Lozinka, string ImePrezime)
{
    public RegisterCommand ToCommand() => new(Email, Lozinka, ImePrezime);
}
