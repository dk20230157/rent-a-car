using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentACar.Domain.Constants;
using RentACar.Domain.Entities;

namespace RentACar.Infrastructure.Persistence.Seed;

/// <summary>
/// Puni bazu fiksnim demo podacima. Poziva se samo u Development okruženju.
/// Svaki korak proverava da li podaci već postoje, pa ponovno pokretanje ne pravi duplikate.
/// </summary>
public static class DbSeeder
{
    public const string AdminEmail = "admin@rentacar.local";
    public const string Klijent1Email = "marko@rentacar.local";
    public const string Klijent2Email = "jelena@rentacar.local";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var db = provider.GetRequiredService<RentACarDbContext>();
        var configuration = provider.GetRequiredService<IConfiguration>();
        var userManager = provider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        var adminPassword = GetRequired(configuration, "Seed:AdminPassword");
        var clientPassword = GetRequired(configuration, "Seed:ClientPassword");

        await SeedRolesAsync(roleManager);

        await SeedUserAsync(userManager, AdminEmail, adminPassword, Uloge.Admin);
        var marko = await SeedUserAsync(userManager, Klijent1Email, clientPassword, Uloge.Klijent);
        var jelena = await SeedUserAsync(userManager, Klijent2Email, clientPassword, Uloge.Klijent);

        await SeedKlijentAsync(db, marko, "Marko Marković");
        await SeedKlijentAsync(db, jelena, "Jelena Jovanović");

        await SeedCatalogAsync(db, marko.Id);
    }

    private static string GetRequired(IConfiguration configuration, string key) =>
        configuration[key] is { Length: > 0 } value
            ? value
            : throw new InvalidOperationException($"Konfiguracioni ključ '{key}' nije podešen (user-secrets).");

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { Uloge.Admin, Uloge.Klijent })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(role)), $"kreiranje uloge {role}");
            }
        }
    }

    private static async Task<IdentityUser> SeedUserAsync(
        UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            EnsureSucceeded(await userManager.CreateAsync(user, password), $"kreiranje korisnika {email}");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), $"dodela uloge {role} korisniku {email}");
        }

        return user;
    }

    private static async Task SeedKlijentAsync(RentACarDbContext db, IdentityUser user, string imePrezime)
    {
        if (await db.Klijenti.AnyAsync(k => k.Id == user.Id))
        {
            return;
        }

        db.Klijenti.Add(new Klijent { Id = user.Id, Email = user.Email!, ImePrezime = imePrezime });
        await db.SaveChangesAsync();
    }

    private static async Task SeedCatalogAsync(RentACarDbContext db, string klijentId)
    {
        if (await db.KategorijeVozila.AnyAsync())
        {
            return;
        }

        var putnicka = new KategorijaVozila { Naziv = "Putnička vozila" };
        var teretna = new KategorijaVozila { Naziv = "Teretna vozila" };
        // Kategorija bez vozila (za demo brisanja kategorije).
        var luksuzna = new KategorijaVozila { Naziv = "Luksuzna vozila" };

        var octavia = new Automobil
        {
            Marka = "Škoda", Model = "Octavia", Registracija = "BG-123-AA",
            DnevnaCena = 45.00m, BrojSedista = 5, KategorijaVozila = putnicka,
        };
        var golf = new Automobil
        {
            Marka = "Volkswagen", Model = "Golf", Registracija = "NS-456-BB",
            DnevnaCena = 40.00m, BrojSedista = 5, KategorijaVozila = putnicka,
        };
        var master = new Kombi
        {
            Marka = "Renault", Model = "Master", Registracija = "BG-789-CC",
            DnevnaCena = 70.00m, Nosivost = 1500, KategorijaVozila = teretna,
        };

        // Oprema sa malom količinom (za demo provere dostupnosti).
        var decjeSediste = new DodatnaOprema { Naziv = "Dečje sedište", CenaPoDanu = 5.00m, UkupnoKomada = 2 };
        var gps = new DodatnaOprema { Naziv = "GPS navigacija", CenaPoDanu = 3.00m, UkupnoKomada = 10 };
        var krovniNosac = new DodatnaOprema { Naziv = "Krovni nosač", CenaPoDanu = 4.00m, UkupnoKomada = 5 };

        // Postojeća rezervacija za Octaviju (za demo preklapanja): 3 dana, sa jednim dečjim sedištem.
        // Datumi su fiksno pomereni od dana seed-a da bi rezervacija bila u budućnosti.
        var danas = DateOnly.FromDateTime(DateTime.Today);
        var datumOd = danas.AddDays(7);
        var datumDo = danas.AddDays(10);
        var brojDana = datumDo.DayNumber - datumOd.DayNumber;
        const int kolicinaSedista = 1;

        var rezervacija = new Rezervacija
        {
            Vozilo = octavia,
            KlijentId = klijentId,
            DatumOd = datumOd,
            DatumDo = datumDo,
            DatumKreiranja = DateTime.UtcNow,
            UkupnaCena = brojDana * (octavia.DnevnaCena + kolicinaSedista * decjeSediste.CenaPoDanu),
            Oprema =
            {
                new RezervacijaOprema
                {
                    DodatnaOprema = decjeSediste,
                    Kolicina = kolicinaSedista,
                    CenaPoDanu = decjeSediste.CenaPoDanu,
                },
            },
        };

        db.KategorijeVozila.AddRange(putnicka, teretna, luksuzna);
        db.Vozila.AddRange(octavia, golf, master);
        db.DodatnaOprema.AddRange(decjeSediste, gps, krovniNosac);
        db.Rezervacije.Add(rezervacija);

        await db.SaveChangesAsync();
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Seed nije uspeo ({operation}): {errors}");
        }
    }
}
