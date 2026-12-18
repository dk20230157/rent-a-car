using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Nalog;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Domain.Constants;
using RentACar.Infrastructure.Persistence;

namespace RentACar.Tests.Infrastructure;

public abstract class ApiTestBase : IAsyncLifetime
{
    protected const string Lozinka = "Test123!lozinka";

    protected const string MestoPreuzimanja = "Aerodrom Nikola Tesla";

    protected RentACarApiFactory Factory { get; } = new();

    protected HttpClient Gost { get; private set; } = null!;

    protected TestData Podaci { get; private set; } = null!;

    protected static DateOnly Danas => DateOnly.FromDateTime(DateTime.Now);

    public async Task InitializeAsync()
    {
        Gost = Factory.CreateClient();
        Podaci = new TestData(Factory.Services);

        using var scope = Factory.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<RentACarDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var uloga in new[] { Uloge.Admin, Uloge.Klijent })
        {
            await roleManager.CreateAsync(new IdentityRole(uloga));
        }
    }

    public async Task DisposeAsync()
    {
        Gost.Dispose();
        await Factory.DisposeAsync();
    }

    protected async Task<HttpClient> RegistrujKlijentaAsync(string email) =>
        (await RegistrujKlijentaSaIdAsync(email)).Klijent;

    protected async Task<(HttpClient Klijent, string Id)> RegistrujKlijentaSaIdAsync(string email)
    {
        var registracija = await Gost.PostAsJsonAsync(
            "/api/nalog/registracija",
            new RegistracijaRequest(email, Lozinka, "Test Klijent"));
        registracija.EnsureSuccessStatusCode();
        var registrovan = await registracija.Content.ReadFromJsonAsync<RegistrovanKlijentDto>();

        return (await PrijaviAsync(email), registrovan!.Id);
    }

    protected async Task<HttpClient> NapraviAdminaAsync(string email)
    {
        using (var scope = Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var admin = new IdentityUser { UserName = email, Email = email };

            Proveri(await userManager.CreateAsync(admin, Lozinka));
            Proveri(await userManager.AddToRoleAsync(admin, Uloge.Admin));
        }

        return await PrijaviAsync(email);
    }

    protected static Task<HttpResponseMessage> RezervisiAsync(
        HttpClient klijent,
        int voziloId,
        DateOnly datumOd,
        DateOnly datumDo,
        params StavkaOpremeRequest[] oprema) =>
        klijent.PostAsJsonAsync(
            "/api/rezervacije",
            new CreateRezervacijaRequest(voziloId, datumOd, datumDo, MestoPreuzimanja, oprema));

    protected static async Task<int> IdIzOdgovoraAsync(HttpResponseMessage odgovor)
    {
        var created = await odgovor.Content.ReadFromJsonAsync<CreatedDto>();
        return created!.Id;
    }

    private async Task<HttpClient> PrijaviAsync(string email)
    {
        var odgovor = await Gost.PostAsJsonAsync("/api/nalog/prijava", new PrijavaRequest(email, Lozinka));
        odgovor.EnsureSuccessStatusCode();

        var token = await odgovor.Content.ReadFromJsonAsync<TokenDto>();

        var klijent = Factory.CreateClient();
        klijent.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        return klijent;
    }

    private static void Proveri(IdentityResult rezultat)
    {
        if (!rezultat.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", rezultat.Errors.Select(e => e.Description)));
        }
    }
}
