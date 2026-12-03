using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Kategorije.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(c => c.Naziv)
            .NotEmpty().WithMessage(Poruke.Obavezno)
            .MaximumLength(100).WithMessage(Poruke.NajviseZnakova);
    }
}
