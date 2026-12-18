using System.Net;
using System.Net.Http.Json;
using RentACar.Application.Dtos.Klijenti;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Rezervacije;

public class StudentskiPopustTests : ApiTestBase
{
    [Fact]
    public async Task Student_dobija_10_posto_popusta_na_ukupnu_cenu()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var opremaId = await Podaci.OpremaAsync("Dečije sedište", cenaPoDanu: 5m, ukupnoKomada: 4);
        var (student, studentId) = await RegistrujKlijentaSaIdAsync("student@test.local");
        var admin = await NapraviAdminaAsync("admin@test.local");

        var oznacavanje = await admin.PutAsJsonAsync(
            $"/api/klijenti/{studentId}/student", new StudentStatusRequest(true));
        Assert.Equal(HttpStatusCode.NoContent, oznacavanje.StatusCode);

        var odgovor = await RezervisiAsync(
            student, voziloId, Danas.AddDays(10), Danas.AddDays(13), new StavkaOpremeRequest(opremaId, 2));

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        var rezervacija = await student.GetFromJsonAsync<RezervacijaDto>(
            $"/api/rezervacije/{await IdIzOdgovoraAsync(odgovor)}");
        Assert.Equal(135m, rezervacija!.UkupnaCena);
    }

    [Fact]
    public async Task Popust_se_zaokruzuje_na_dve_decimale()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        var voziloId = await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 33.35m);
        var (student, studentId) = await RegistrujKlijentaSaIdAsync("student@test.local");
        var admin = await NapraviAdminaAsync("admin@test.local");
        await admin.PutAsJsonAsync($"/api/klijenti/{studentId}/student", new StudentStatusRequest(true));

        var odgovor = await RezervisiAsync(student, voziloId, Danas.AddDays(10), Danas.AddDays(11));

        Assert.Equal(HttpStatusCode.Created, odgovor.StatusCode);
        var rezervacija = await student.GetFromJsonAsync<RezervacijaDto>(
            $"/api/rezervacije/{await IdIzOdgovoraAsync(odgovor)}");
        Assert.Equal(30.02m, rezervacija!.UkupnaCena);
    }

    [Fact]
    public async Task Klijent_ne_moze_sam_sebe_da_oznaci_kao_studenta()
    {
        var (klijent, klijentId) = await RegistrujKlijentaSaIdAsync("klijent@test.local");

        var odgovor = await klijent.PutAsJsonAsync(
            $"/api/klijenti/{klijentId}/student", new StudentStatusRequest(true));

        Assert.Equal(HttpStatusCode.Forbidden, odgovor.StatusCode);
    }

    [Fact]
    public async Task Oznacavanje_nepostojeceg_klijenta_vraca_404()
    {
        var admin = await NapraviAdminaAsync("admin@test.local");

        var odgovor = await admin.PutAsJsonAsync(
            "/api/klijenti/nepostojeci-id/student", new StudentStatusRequest(true));

        Assert.Equal(HttpStatusCode.NotFound, odgovor.StatusCode);
    }
}
