using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Rezervacije.GetMyReservations;

public class GetMyReservationsQueryValidator : AbstractValidator<GetMyReservationsQuery>
{
    public GetMyReservationsQueryValidator()
    {
        RuleFor(q => q.KlijentId).NotEmpty().WithMessage(Poruke.Obavezno);
    }
}
