namespace RentACar.Application.Dtos.Nalog;

/// <summary>Odgovor na registraciju (201). Za pristup API-ju klijent se zatim prijavljuje.</summary>
public record RegistrovanKlijentDto(string Id, string Email);
