using RentACar.Application.Features.Nalog.Register;

namespace RentACar.Application.Dtos.Nalog;

/// <summary>Telo zahteva POST /api/nalog/registracija.</summary>
public record RegistracijaRequest(string Email, string Lozinka, string ImePrezime)
{
    public RegisterCommand ToCommand() => new(Email, Lozinka, ImePrezime);
}
