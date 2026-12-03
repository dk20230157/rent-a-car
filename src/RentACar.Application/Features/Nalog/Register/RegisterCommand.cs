using MediatR;

namespace RentACar.Application.Features.Nalog.Register;

/// <summary>Registracija novog klijenta. Vraća Id korisnika (isti je i Id klijenta).</summary>
public record RegisterCommand(string Email, string Lozinka, string ImePrezime) : IRequest<string>;
