# Pravila arhitekture

1. **Kontroler nema logiku.** Kontroler samo šalje MediatR zahtev i vraća rezultat. Ne koristi `DbContext` ni repozitorijume i ne računa ništa.
2. **Ulaz se uvek validira kroz FluentValidation.** Svaka nova ili izmenjena komanda ima validator. Nema ručnih `if` provera ulaza u kontroleru ili handleru.
3. **Podacima se pristupa samo preko repozitorijuma i Unit of Work-a.** Handler i validator ne koriste `DbContext` direktno. API nikad ne vraća entitete, samo DTO-ove.
