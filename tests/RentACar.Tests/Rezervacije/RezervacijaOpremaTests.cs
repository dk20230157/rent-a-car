using System.Net;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class RezervacijaOpremaTests : ApiTestBase
{
    [Fact]
    public async Task Trazeno_vise_opreme_nego_sto_postoji_vraca_409_i_nista_ne_cuva()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var opremaId = await Podaci.OpremaAsync("GPS", cenaPoDanu: 5m, ukupnoKomada: 2);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await RezervisiAsync(
            klijent, voziloId, Danas.AddDays(10), Danas.AddDays(13), new StavkaOpremeRequest(opremaId, 3));

        Assert.Equal(HttpStatusCode.Conflict, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
        Assert.Equal(0, await Podaci.BrojStavkiOpremeAsync());
    }
}
