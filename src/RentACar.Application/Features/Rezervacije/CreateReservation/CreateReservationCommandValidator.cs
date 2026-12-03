using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Rezervacije.CreateReservation;

/// <summary>
/// Pravila koja ne zahtevaju bazu. Postojanje vozila/opreme, preklapanje i dostupnost proverava handler.
/// </summary>
public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    private readonly TimeProvider _timeProvider;

    public CreateReservationCommandValidator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;

        RuleFor(c => c.KlijentId).NotEmpty().WithMessage(Poruke.Obavezno);

        RuleFor(c => c.VoziloId).GreaterThan(0).WithMessage(Poruke.NeispravanId);

        // Pravilo 3: DatumOd nije u prošlosti (danas je dozvoljeno).
        RuleFor(c => c.DatumOd)
            .Must(datumOd => datumOd >= Danas())
            .WithMessage("Datum početka rezervacije ne može biti u prošlosti.");

        // Pravilo 3: DatumDo > DatumOd, pa rezervacija traje najmanje 1 dan.
        RuleFor(c => c.DatumDo)
            .GreaterThan(c => c.DatumOd)
            .WithMessage("Datum završetka mora biti posle datuma početka.");

        RuleFor(c => c.Oprema)
            .NotNull().WithMessage(Poruke.Obavezno);

        // Ista oprema je jedna stavka (složeni ključ RezervacijaId + DodatnaOpremaId); za više komada služi Kolicina.
        RuleFor(c => c.Oprema)
            .Must(oprema => oprema.Select(s => s.DodatnaOpremaId).Distinct().Count() == oprema.Count)
            .When(c => c.Oprema is not null)
            .WithMessage("Ista oprema je navedena više puta; za više komada povećajte količinu.");

        RuleForEach(c => c.Oprema).ChildRules(stavka =>
        {
            stavka.RuleFor(s => s.DodatnaOpremaId).GreaterThan(0).WithMessage(Poruke.NeispravanId);

            // Pravilo 5: količina je najmanje 1.
            stavka.RuleFor(s => s.Kolicina)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Količina opreme mora biti najmanje 1.");
        }).When(c => c.Oprema is not null);
    }

    private DateOnly Danas() => DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
}
