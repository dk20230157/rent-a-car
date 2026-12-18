using System.Net;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class RezervacijaPreklapanjeTests : ApiTestBase
{
    [Fact]
    public async Task Preklapanje_perioda_za_isto_vozilo_vraca_409_i_nista_ne_cuva()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var prva = await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(15));
        Assert.Equal(HttpStatusCode.Created, prva.StatusCode);

        var druga = await RezervisiAsync(klijent, voziloId, Danas.AddDays(12), Danas.AddDays(18));

        Assert.Equal(HttpStatusCode.Conflict, druga.StatusCode);
        Assert.Equal(1, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Novi_period_koji_pocinje_na_dan_zavrsetka_starog_je_dozvoljen()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var prva = await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(15));
        Assert.Equal(HttpStatusCode.Created, prva.StatusCode);

        var druga = await RezervisiAsync(klijent, voziloId, Danas.AddDays(15), Danas.AddDays(18));

        Assert.Equal(HttpStatusCode.Created, druga.StatusCode);
        Assert.Equal(2, await Podaci.BrojRezervacijaAsync());
    }
}
