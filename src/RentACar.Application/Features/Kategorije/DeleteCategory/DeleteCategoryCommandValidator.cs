using FluentValidation;
using RentACar.Application.Common.Validation;

namespace RentACar.Application.Features.Kategorije.DeleteCategory;

public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(Poruke.NeispravanId);
    }
}
