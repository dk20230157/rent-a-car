using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Klijenti.SetStudentStatus;

public class SetStudentStatusCommandValidator : AbstractValidator<SetStudentStatusCommand>
{
    public SetStudentStatusCommandValidator()
    {
        RuleFor(c => c.KlijentId).NotEmpty().WithMessage(Poruke.Obavezno);
    }
}
