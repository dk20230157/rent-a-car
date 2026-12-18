using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    private readonly TimeProvider _timeProvider;

    public CreateReservationCommandValidator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;

        RuleFor(c => c.KlijentId).NotEmpty().WithMessage(Poruke.Obavezno);

        RuleFor(c => c.VoziloId).GreaterThan(0).WithMessage(Poruke.NeispravanId);

        RuleFor(c => c.DatumOd)
            .Must(datumOd => datumOd >= Danas())
            .WithMessage("Datum početka rezervacije ne može biti u prošlosti.");

        RuleFor(c => c.DatumDo)
            .GreaterThan(c => c.DatumOd)
            .WithMessage("Datum završetka mora biti posle datuma početka.");

        RuleFor(c => c.MestoPreuzimanja)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(200).WithMessage(Poruke.NajviseZnakova);

        RuleFor(c => c.Oprema)
            .NotNull().WithMessage(Poruke.Obavezno);

        RuleFor(c => c.Oprema)
            .Must(oprema => oprema.Select(s => s.DodatnaOpremaId).Distinct().Count() == oprema.Count)
            .When(c => c.Oprema is not null)
            .WithMessage("Ista oprema je navedena više puta; za više komada povećajte količinu.");

        RuleForEach(c => c.Oprema).ChildRules(stavka =>
        {
            stavka.RuleFor(s => s.DodatnaOpremaId).GreaterThan(0).WithMessage(Poruke.NeispravanId);

            stavka.RuleFor(s => s.Kolicina)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Količina opreme mora biti najmanje 1.");
        }).When(c => c.Oprema is not null);
    }

    private DateOnly Danas() => DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
}
