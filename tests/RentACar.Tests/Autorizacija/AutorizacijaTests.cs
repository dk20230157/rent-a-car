using System.Net;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Autorizacija;

public class AutorizacijaTests : ApiTestBase
{
    [Fact]
    public async Task Kreiranje_rezervacije_bez_tokena_vraca_401()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);

        var odgovor = await RezervisiAsync(Gost, voziloId, Danas.AddDays(10), Danas.AddDays(13));

        Assert.Equal(HttpStatusCode.Unauthorized, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Klijent_ne_vidi_tudju_rezervaciju_dobija_404()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var vlasnik = await RegistrujKlijentaAsync("vlasnik@test.local");
        var drugi = await RegistrujKlijentaAsync("drugi@test.local");

        var kreiranje = await RezervisiAsync(vlasnik, voziloId, Danas.AddDays(10), Danas.AddDays(13));
        Assert.Equal(HttpStatusCode.Created, kreiranje.StatusCode);
        var putanja = $"/api/rezervacije/{await IdIzOdgovoraAsync(kreiranje)}";

        Assert.Equal(HttpStatusCode.OK, (await vlasnik.GetAsync(putanja)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await drugi.GetAsync(putanja)).StatusCode);
    }
}
