using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Vozila;

public abstract class VoziloPodaciValidator<T> : AbstractValidator<T>
    where T : IVoziloPodaci
{
    protected VoziloPodaciValidator()
    {
        RuleFor(v => v.Tip)
            .IsInEnum().WithMessage("Tip vozila mora biti Automobil ili Kombi.");

        RuleFor(v => v.Marka)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(50).WithMessage(Poruke.NajviseZnakova);

        RuleFor(v => v.Model)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(50).WithMessage(Poruke.NajviseZnakova);

        RuleFor(v => v.Registracija)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(20).WithMessage(Poruke.NajviseZnakova);

        RuleFor(v => v.DnevnaCena)
            .GreaterThan(0).WithMessage(Poruke.VeceOdNule)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true).WithMessage(Poruke.Iznos);

        RuleFor(v => v.KategorijaVozilaId)
            .GreaterThan(0).WithMessage(Poruke.NeispravanId);

        When(v => v.Tip == TipVozila.Automobil, () =>
        {
            RuleFor(v => v.BrojSedista)
                .NotNull().WithMessage("Za automobil je obavezan broj sedišta.")
                .GreaterThan(0).WithMessage(Poruke.VeceOdNule);
            RuleFor(v => v.Nosivost)
                .Null().WithMessage("Automobil nema nosivost; to polje je samo za kombi.");
        });

        When(v => v.Tip == TipVozila.Kombi, () =>
        {
            RuleFor(v => v.Nosivost)
                .NotNull().WithMessage("Za kombi je obavezna nosivost.")
                .GreaterThan(0).WithMessage(Poruke.VeceOdNule);
            RuleFor(v => v.BrojSedista)
                .Null().WithMessage("Kombi nema broj sedišta; to polje je samo za automobil.");
        });
    }
}
