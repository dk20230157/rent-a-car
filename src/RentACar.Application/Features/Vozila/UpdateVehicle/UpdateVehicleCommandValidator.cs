using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Vozila.UpdateVehicle;

public class UpdateVehicleCommandValidator : VoziloPodaciValidator<UpdateVehicleCommand>
{
    public UpdateVehicleCommandValidator()
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(Poruke.NeispravanId);
    }
}
