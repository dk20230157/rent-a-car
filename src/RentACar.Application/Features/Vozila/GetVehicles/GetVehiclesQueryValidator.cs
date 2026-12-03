using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Vozila.GetVehicles;

public class GetVehiclesQueryValidator : AbstractValidator<GetVehiclesQuery>
{
    public GetVehiclesQueryValidator()
    {
        RuleFor(q => q.KategorijaVozilaId)
            .GreaterThan(0).When(q => q.KategorijaVozilaId is not null).WithMessage(Poruke.NeispravanId);

        // Filter po slobodnom periodu ima smisla samo sa oba datuma.
        RuleFor(q => q)
            .Must(q => q.SlobodnoOd.HasValue == q.SlobodnoDo.HasValue)
            .WithName("Period")
            .WithMessage("Za pretragu slobodnih vozila zadaju se oba datuma: SlobodnoOd i SlobodnoDo.");

        RuleFor(q => q.SlobodnoDo)
            .GreaterThan(q => q.SlobodnoOd)
            .When(q => q.SlobodnoOd.HasValue && q.SlobodnoDo.HasValue)
            .WithMessage("SlobodnoDo mora biti posle SlobodnoOd.");
    }
}
