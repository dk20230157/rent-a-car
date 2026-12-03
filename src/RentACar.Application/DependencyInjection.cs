using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RentACar.Application.Common.Behaviors;

namespace RentACar.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(config =>
        {
            // Svi handleri (IRequestHandler) iz ovog projekta se registruju automatski.
            config.RegisterServicesFromAssembly(assembly);

            // Pre svakog handlera se pokreće validacija zahteva.
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // Svi validatori (AbstractValidator<T>) iz ovog projekta.
        services.AddValidatorsFromAssembly(assembly);

        // Sistemski sat; u testovima se može zameniti lažnim.
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
