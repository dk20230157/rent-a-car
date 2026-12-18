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

    [HttpGet]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetAllReservationsQuery(), cancellationToken)).ToDto());

    [HttpGet("moje")]
    [Authorize(Roles = Uloge.Klijent)]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetMine(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetMyReservationsQuery(User.GetKorisnikId()), cancellationToken)).ToDto());

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{Uloge.Admin},{Uloge.Klijent}")]
    public async Task<ActionResult<RezervacijaDto>> GetById(int id, CancellationToken cancellationToken)
    {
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

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Uloge.Klijent)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelReservationCommand(id, User.GetKorisnikId()), cancellationToken);
        return NoContent();
    }
}
