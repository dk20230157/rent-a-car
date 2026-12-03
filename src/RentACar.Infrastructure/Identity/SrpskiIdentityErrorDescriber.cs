using Microsoft.AspNetCore.Identity;

namespace RentACar.Infrastructure.Identity;

/// <summary>
/// Poruke Identity-ja na srpskom (podrazumevane su na engleskom). Menjaju se samo poruke koje korisnik
/// može da dobije pri registraciji; same provere ostaju Identity-jeve.
/// </summary>
public class SrpskiIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length) =>
        new() { Code = nameof(PasswordTooShort), Description = $"Lozinka mora imati najmanje {length} znakova." };

    public override IdentityError PasswordRequiresDigit() =>
        new() { Code = nameof(PasswordRequiresDigit), Description = "Lozinka mora imati bar jednu cifru (0-9)." };

    public override IdentityError PasswordRequiresLower() =>
        new() { Code = nameof(PasswordRequiresLower), Description = "Lozinka mora imati bar jedno malo slovo (a-z)." };

    public override IdentityError PasswordRequiresUpper() =>
        new() { Code = nameof(PasswordRequiresUpper), Description = "Lozinka mora imati bar jedno veliko slovo (A-Z)." };

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Lozinka mora imati bar jedan znak koji nije slovo ni cifra (npr. ! ili #)." };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"Lozinka mora imati najmanje {uniqueChars} različitih znakova." };

    public override IdentityError DuplicateEmail(string email) =>
        new() { Code = nameof(DuplicateEmail), Description = $"Nalog sa email adresom '{email}' već postoji." };

    public override IdentityError DuplicateUserName(string userName) =>
        new() { Code = nameof(DuplicateUserName), Description = $"Nalog '{userName}' već postoji." };

    public override IdentityError InvalidEmail(string? email) =>
        new() { Code = nameof(InvalidEmail), Description = $"Email adresa '{email}' nije ispravna." };

    public override IdentityError InvalidUserName(string? userName) =>
        new() { Code = nameof(InvalidUserName), Description = $"Korisničko ime '{userName}' sadrži nedozvoljene znakove." };
}
