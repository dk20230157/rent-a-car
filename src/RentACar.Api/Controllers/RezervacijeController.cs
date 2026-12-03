using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Api.Auth;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Application.Features.Rezervacije.CancelReservation;
using RentACar.Application.Features.Rezervacije.GetAllReservations;
using RentACar.Application.Features.Rezervacije.GetMyReservations;
using RentACar.Application.Features.Rezervacije.GetReservationById;
using RentACar.Domain.Constants;

namespace RentACar.Api.Controllers;

/// <summary>
/// Sve rute traže prijavu. Id klijenta se uzima isključivo iz tokena (<see cref="ClaimsPrincipalExtensions.GetKorisnikId"/>),
/// nikad iz zahteva, pa klijent ne može da radi u tuđe ime.
/// </summary>
[ApiController]
[Authorize]
[Route("api/rezervacije")]
public class RezervacijeController : ControllerBase
{
    private readonly ISender _sender;

    public RezervacijeController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Sve rezervacije (administrator).</summary>
    [HttpGet]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetAllReservationsQuery(), cancellationToken)).ToDto());

    /// <summary>Rezervacije prijavljenog klijenta.</summary>
    [HttpGet("moje")]
    [Authorize(Roles = Uloge.Klijent)]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetMine(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetMyReservationsQuery(User.GetKorisnikId()), cancellationToken)).ToDto());

    /// <summary>
    /// Jedna rezervacija. Administrator vidi svaku; klijent samo svoju, a tuđa je za njega 404 (kao da ne postoji).
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Uloge.Admin},{Uloge.Klijent}")]
    public async Task<ActionResult<RezervacijaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        // null = bez provere vlasništva (administrator); inače handler proverava da je rezervacija ovog klijenta.
        var klijentId = User.IsInRole(Uloge.Admin) ? null : User.GetKorisnikId();

        return Ok((await _sender.Send(new GetReservationByIdQuery(id, klijentId), cancellationToken)).ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Uloge.Klijent)]
    public async Task<ActionResult<CreatedDto>> Create(CreateRezervacijaRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(User.GetKorisnikId()), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedDto(id));
    }

    /// <summary>Otkazivanje sopstvene rezervacije.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Uloge.Klijent)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelReservationCommand(id, User.GetKorisnikId()), cancellationToken);
        return NoContent();
    }
}
