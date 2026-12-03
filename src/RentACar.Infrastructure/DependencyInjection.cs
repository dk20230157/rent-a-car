using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Infrastructure.Persistence;
using RentACar.Infrastructure.Persistence.Repositories;

namespace RentACar.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' nije podešen (user-secrets: ConnectionStrings:DefaultConnection).");

        services.AddDbContext<RentACarDbContext>(options => options.UseSqlServer(connectionString));

        services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<RentACarDbContext>();

        // Scoped: jedan primerak po HTTP zahtevu, isti kao DbContext.
        services.AddScoped<IKategorijaVozilaRepository, KategorijaVozilaRepository>();
        services.AddScoped<IVoziloRepository, VoziloRepository>();
        services.AddScoped<IRezervacijaRepository, RezervacijaRepository>();
        services.AddScoped<IDodatnaOpremaRepository, DodatnaOpremaRepository>();
        services.AddScoped<IKlijentRepository, KlijentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
