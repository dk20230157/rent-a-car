using System.Net;
using System.Net.Http.Json;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class MestoPreuzimanjaTests : ApiTestBase
{
    [Fact]
    public async Task Mesto_preuzimanja_se_vidi_u_pregledu_rezervacije()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");
        var admin = await NapraviAdminaAsync("admin@test.local");

        var odgovor = await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12));

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        var id = await IdIzOdgovoraAsync(odgovor);

        var pojedinacna = await klijent.GetFromJsonAsync<RezervacijaDto>($"/api/rezervacije/{id}");
        var moje = await klijent.GetFromJsonAsync<List<RezervacijaDto>>("/api/rezervacije/moje");
        var sve = await admin.GetFromJsonAsync<List<RezervacijaDto>>("/api/rezervacije");

        Assert.Equal(MestoPreuzimanja, pojedinacna!.MestoPreuzimanja);
        Assert.Equal(MestoPreuzimanja, Assert.Single(moje!).MestoPreuzimanja);
        Assert.Equal(MestoPreuzimanja, Assert.Single(sve!).MestoPreuzimanja);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Rezervacija_bez_mesta_preuzimanja_vraca_400(string? mesto)
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await klijent.PostAsJsonAsync("/api/rezervacije", new
        {
            voziloId,
            datumOd = Danas.AddDays(10),
            datumDo = Danas.AddDays(12),
            mestoPreuzimanja = mesto,
        });

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
    }

    [Fact]
    public async Task Predugacko_mesto_preuzimanja_vraca_400()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await klijent.PostAsJsonAsync(
            "/api/rezervacije",
            new CreateRezervacijaRequest(voziloId, Danas.AddDays(10), Danas.AddDays(12), new string('a', 201), null));

        Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        Assert.Equal(0, await Podaci.BrojRezervacijaAsync());
    }
}
