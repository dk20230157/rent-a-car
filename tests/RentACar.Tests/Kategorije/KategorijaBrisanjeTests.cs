using System.Net;
using RentACar.Tests.Infrastructure;

namespace RentACar.Tests.Kategorije;

public class KategorijaBrisanjeTests : ApiTestBase
{
    [Fact]
    public async Task Brisanje_kategorije_koja_ima_vozila_vraca_409()
    {
        var kategorijaId = await Podaci.KategorijaAsync();
        await Podaci.AutomobilAsync(kategorijaId, dnevnaCena: 40m);
        var admin = await NapraviAdminaAsync("admin@test.local");

        var odgovor = await admin.DeleteAsync($"/api/kategorije/{kategorijaId}");

        Assert.Equal(HttpStatusCode.Conflict, odgovor.StatusCode);
        Assert.True(await Podaci.KategorijaPostojiAsync(kategorijaId));
    }
}
