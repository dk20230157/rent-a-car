using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Vozila.DeleteVehicle;

public class DeleteVehicleCommandValidator : AbstractValidator<DeleteVehicleCommand>
{
    public DeleteVehicleCommandValidator()
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(Poruke.NeispravanId);
    }
}
