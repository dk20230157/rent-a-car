using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RentACar.Domain.Entities;
using RentACar.Infrastructure.Persistence;

namespace RentACar.Tests.Infrastructure;

public class TestData
{
    private readonly IServiceProvider _services;

    public TestData(IServiceProvider services)
    {
        _services = services;
    }

    public async Task<int> KategorijaAsync(string naziv = "Test kategorija")
    {
        var kategorija = new KategorijaVozila { Naziv = naziv };
        await SacuvajAsync(db => db.KategorijeVozila.Add(kategorija));
        return kategorija.Id;
    }

    public async Task<int> AutomobilAsync(int kategorijaId, decimal dnevnaCena, string registracija = "BG-001-TT")
    {
        var automobil = new Automobil
        {
            Marka = "Test",
            Model = "Model",
            Registracija = registracija,
            DnevnaCena = dnevnaCena,
            BrojSedista = 5,
            KategorijaVozilaId = kategorijaId,
        };
        await SacuvajAsync(db => db.Automobili.Add(automobil));
        return automobil.Id;
    }

    public async Task<int> OpremaAsync(string naziv, decimal cenaPoDanu, int ukupnoKomada)
    {
        var oprema = new DodatnaOprema { Naziv = naziv, CenaPoDanu = cenaPoDanu, UkupnoKomada = ukupnoKomada };
        await SacuvajAsync(db => db.DodatnaOprema.Add(oprema));
        return oprema.Id;
    }

    public async Task<int> RezervacijaAsync(string klijentId, int voziloId, DateOnly datumOd, DateOnly datumDo)
    {
        var rezervacija = new Rezervacija
        {
            KlijentId = klijentId,
            VoziloId = voziloId,
            DatumOd = datumOd,
            DatumDo = datumDo,
            MestoPreuzimanja = "Test",
            DatumKreiranja = DateTime.UtcNow,
        };
        await SacuvajAsync(db => db.Rezervacije.Add(rezervacija));
        return rezervacija.Id;
    }

    public Task<int> BrojRezervacijaAsync() => CitajAsync(db => db.Rezervacije.CountAsync());

    public Task<int> BrojStavkiOpremeAsync() => CitajAsync(db => db.RezervacijeOprema.CountAsync());

    public Task<bool> KategorijaPostojiAsync(int id) => CitajAsync(db => db.KategorijeVozila.AnyAsync(k => k.Id == id));

    private async Task SacuvajAsync(Action<RentACarDbContext> dodaj)
    {
        using var scope = _services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RentACarDbContext>();
        dodaj(db);
        await db.SaveChangesAsync();
    }

    private async Task<T> CitajAsync<T>(Func<RentACarDbContext, Task<T>> upit)
    {
        using var scope = _services.CreateScope();
        return await upit(scope.ServiceProvider.GetRequiredService<RentACarDbContext>());
    }
}
