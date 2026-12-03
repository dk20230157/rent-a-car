using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Nalog.Register;

/// <summary>
/// Oblik podataka. Pravila jačine lozinke (cifra, veliko slovo...) proverava Identity, na jednom mestu,
/// pa se ovde ne ponavljaju; njegove greške handler vraća kao 400 za polje "lozinka".
/// </summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        // Dužine su iste kao u bazi (AspNetUsers.Email 256, Klijenti.ImePrezime 100).
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(256).WithMessage(Poruke.NajviseZnakova)
            .EmailAddress().WithMessage("Email adresa nije ispravna.");

        RuleFor(c => c.Lozinka)
            .NotEmpty().WithMessage(Poruke.Obavezno);

        RuleFor(c => c.ImePrezime)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(100).WithMessage(Poruke.NajviseZnakova);
    }
}
