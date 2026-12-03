using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace RentACar.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Svi handleri (IRequestHandler) iz ovog projekta se registruju automatski.
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));

        // Sistemski sat; u testovima se može zameniti lažnim.
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
