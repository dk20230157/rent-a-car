using System.Net;
using System.Net.Http.Json;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Application.Dtos.Vozila;
using RentACar.Application.Features.Vozila;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class RezervacijaCenaTests : ApiTestBase
{
    [Fact]
    public async Task Rezervacija_tri_dana_sa_opremom_racuna_ukupnu_cenu()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var opremaId = await Podaci.OpremaAsync("Dečije sedište", cenaPoDanu: 5m, ukupnoKomada: 4);
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");

        var odgovor = await RezervisiAsync(
            klijent, voziloId, Danas.AddDays(10), Danas.AddDays(13), new StavkaOpremeRequest(opremaId, 2));

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        var rezervacija = await klijent.GetFromJsonAsync<RezervacijaDto>(
            $"/api/rezervacije/{await IdIzOdgovoraAsync(odgovor)}");
        Assert.Equal(150m, rezervacija!.UkupnaCena);
    }

    [Fact]
    public async Task Promena_dnevne_cene_ne_menja_postojecu_rezervaciju()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m, registracija: "BG-777-AA");
        var klijent = await RegistrujKlijentaAsync("klijent@test.local");
        var admin = await NapraviAdminaAsync("admin@test.local");

        var kreiranje = await RezervisiAsync(klijent, voziloId, Danas.AddDays(10), Danas.AddDays(12));
        Assert.Equal(HttpStatusCode.Created, kreiranje.StatusCode);
        var rezervacijaId = await IdIzOdgovoraAsync(kreiranje);

        var izmena = await admin.PutAsJsonAsync(
            $"/api/vozila/{voziloId}",
            new VoziloRequest(TipVozila.Automobil, "Test", "Model", "BG-777-AA", 100m, kategorijaId, 5, null));
        Assert.Equal(HttpStatusCode.NoContent, izmena.StatusCode);

        var rezervacija = await klijent.GetFromJsonAsync<RezervacijaDto>($"/api/rezervacije/{rezervacijaId}");
        Assert.Equal(80m, rezervacija!.UkupnaCena);
    }
}
