using System.Net;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class LimitAktivnihRezervacijaTests : ApiTestBase
{
    [Fact]
    public async Task Treca_aktivna_rezervacija_vraca_409_i_nista_ne_cuva()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(20), Danas.AddDays(22))).StatusCode);

        var treca = await RezervisiAsync(klijent, voziloId, Danas.AddDays(30), Danas.AddDays(32));

        Assert.Equal(HttpStatusCode.Conflict, treca.StatusCode);
        Assert.Equal(2, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Zavrsene_rezervacije_se_ne_racunaju()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var (klijent, klijentId) = await RegistrujKlijentaSaIdAsync("klijent@test.local");

        await Podaci.RezervacijaAsync(klijentId, voziloId, Danas.AddDays(-20), Danas.AddDays(-15));
        await Podaci.RezervacijaAsync(klijentId, voziloId, Danas.AddDays(-5), Danas.AddDays(-1));

        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(20), Danas.AddDays(22))).StatusCode);
        Assert.Equal(4, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Rezervacija_koja_se_zavrsava_danas_je_jos_aktivna()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var (klijent, klijentId) = await RegistrujKlijentaSaIdAsync("klijent@test.local");

        await Podaci.RezervacijaAsync(klijentId, voziloId, Danas.AddDays(-3), Danas);
        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12))).StatusCode);

        var treca = await RezervisiAsync(klijent, voziloId, Danas.AddDays(20), Danas.AddDays(22));

        Assert.Equal(HttpStatusCode.Conflict, treca.StatusCode);
        Assert.Equal(2, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Posle_otkazivanja_klijent_moze_ponovo_da_rezervise()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var prva = await IdIzOdgovoraAsync(await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12)));
        Assert.Equal(HttpStatusCode.Created, (await RezervisiAsync(klijent, voziloId, Danas.AddDays(20), Danas.AddDays(22))).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await klijent.DeleteAsync($"/api/rezervacije/{prva}")).StatusCode);

        var nova = await RezervisiAsync(klijent, voziloId, Danas.AddDays(30), Danas.AddDays(32));

        Assert.Equal(HttpStatusCode.Created, nova.StatusCode);
        Assert.Equal(2, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Limit_vazi_po_klijentu()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var prvi = await RegistrujKlijentaAsync("prvi@test.local");
        var drugi = await RegistrujKlijentaAsync("drugi@test.local");

        await RezervisiAsync(prvi, voziloId, Danas.AddDays(10), Danas.AddDays(12));
        await RezervisiAsync(prvi, voziloId, Danas.AddDays(20), Danas.AddDays(22));

        var odgovor = await RezervisiAsync(drugi, voziloId, Danas.AddDays(30), Danas.AddDays(32));

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        Assert.Equal(3, await Podaci.BrojRezervacijaAsync());
    }
}
