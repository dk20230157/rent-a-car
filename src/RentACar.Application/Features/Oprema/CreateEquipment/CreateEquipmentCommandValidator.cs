using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Oprema.CreateEquipment;

public class CreateEquipmentCommandValidator : AbstractValidator<CreateEquipmentCommand>
{
    public CreateEquipmentCommandValidator()
    {
        RuleFor(c => c.Naziv)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(100).WithMessage(Poruke.NajviseZnakova);

        RuleFor(c => c.CenaPoDanu)
            .GreaterThan(0).WithMessage(Poruke.VeceOdNule)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true).WithMessage(Poruke.Iznos);

        RuleFor(c => c.UkupnoKomada)
            .GreaterThanOrEqualTo(0).WithMessage("Polje '{PropertyPath}' ne može biti negativno.");
    }
}
