namespace RentACar.Infrastructure.Identity;

/// <summary>
/// Podešavanja JWT-a iz konfiguracije, sekcija "Jwt". Issuer, Audience i TrajanjeMinuta su u appsettings.json;
/// Key je tajna i dolazi iz user-secrets (Jwt:Key). Isti objekat koristi i pravljenje tokena (Infrastructure)
/// i njegova provera (Api), pa ne mogu da se razlikuju.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>HS256 traži ključ od najmanje 256 bita (32 bajta).</summary>
    public const int MinimalnaDuzinaKljucaBajtova = 32;

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int TrajanjeMinuta { get; set; } = 60;
}
