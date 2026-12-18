using System.Net;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class RezervacijaDatumiTests : ApiTestBase
{
    [Fact]
    public async Task DatumDo_pre_DatumOd_vraca_400()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await RezervisiAsync(klijent, voziloId, Danas.AddDays(15), Danas.AddDays(12));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task DatumOd_u_proslosti_vraca_400()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await RezervisiAsync(klijent, voziloId, Danas.AddDays(-1), Danas.AddDays(3));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
    }
}
