using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Rezervacije.CancelReservation;

public class CancelReservationCommandValidator : AbstractValidator<CancelReservationCommand>
{
    public CancelReservationCommandValidator()
    {
        RuleFor(c => c.RezervacijaId).GreaterThan(0).WithMessage(Poruke.NeispravanId);
        RuleFor(c => c.KlijentId).NotEmpty().WithMessage(Poruke.Obavezno);
    }
}
