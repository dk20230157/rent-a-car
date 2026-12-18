using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Nalog.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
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
