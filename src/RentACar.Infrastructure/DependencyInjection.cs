using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentACar.Application.Abstractions.Identity;
using RentACar.Application.Abstractions.Persistence;
using RentACar.Infrastructure.Identity;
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

        services.AddIdentityCore<IdentityUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<RentACarDbContext>()
            .AddErrorDescriber<SrpskiIdentityErrorDescriber>();

        services.AddScoped<IKategorijaVozilaRepository, KategorijaVozilaRepository>();
        services.AddScoped<IVoziloRepository, VoziloRepository>();
        services.AddScoped<IRezervacijaRepository, RezervacijaRepository>();
        services.AddScoped<IDodatnaOpremaRepository, DodatnaOpremaRepository>();
        services.AddScoped<IKlijentRepository, KlijentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IIdentityService, IdentityService>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                o => Encoding.UTF8.GetByteCount(o.Key) >= JwtOptions.MinimalnaDuzinaKljucaBajtova,
                $"Konfiguracioni ključ 'Jwt:Key' nije podešen ili je kraći od {JwtOptions.MinimalnaDuzinaKljucaBajtova} bajta (user-secrets).")
            .Validate(
                o => o.Issuer.Length > 0 && o.Audience.Length > 0 && o.TrajanjeMinuta > 0,
                "Jwt:Issuer, Jwt:Audience i Jwt:TrajanjeMinuta moraju biti podešeni (appsettings.json).")
            .ValidateOnStart();

        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
