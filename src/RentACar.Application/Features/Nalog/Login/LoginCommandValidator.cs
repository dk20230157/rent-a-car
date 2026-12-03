using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Nalog.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(c => c.Email).NotEmpty().WithMessage(Poruke.Obavezno);
        RuleFor(c => c.Lozinka).NotEmpty().WithMessage(Poruke.Obavezno);
    }
}
