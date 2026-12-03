using FluentValidation;
using MediatR;

namespace RentACar.Application.Common.Behaviors;

/// <summary>
/// Korak MediatR pipeline-a koji se izvršava pre svakog handlera: pokreće sve FluentValidation
/// validatore registrovane za tip zahteva. Ako ima grešaka, baca <see cref="ValidationException"/>
/// (middleware u API-ju ga pretvara u 400), a handler se uopšte ne poziva.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var rezultati = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var greske = rezultati
            .SelectMany(r => r.Errors)
            .Where(g => g is not null)
            .ToList();

        if (greske.Count > 0)
        {
            throw new ValidationException(greske);
        }

        return await next();
    }
}
