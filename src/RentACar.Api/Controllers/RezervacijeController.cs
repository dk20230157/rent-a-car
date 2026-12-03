using MediatR;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Rezervacije;
using RentACar.Application.Features.Rezervacije.CancelReservation;
using RentACar.Application.Features.Rezervacije.GetAllReservations;
using RentACar.Application.Features.Rezervacije.GetMyReservations;
using RentACar.Application.Features.Rezervacije.GetReservationById;

namespace RentACar.Api.Controllers;

// TODO(Identity/JWT): klijentId privremeno dolazi kao parametar u query stringu (?klijentId=...),
// jer još nema prijave. U koraku Identity/JWT parametar se uklanja i klijentId se čita iz tokena
// (claim sa Id korisnika), a akcije dobijaju [Authorize] i proveru uloge. Dok je ovako, svako može
// da se predstavi kao bilo koji klijent: NE KORISTITI van razvoja.
[ApiController]
[Route("api/rezervacije")]
public class RezervacijeController : ControllerBase
{
    private readonly ISender _sender;

    public RezervacijeController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Sve rezervacije (administrator).</summary>
    // TODO(Identity/JWT): [Authorize(Roles = Uloge.Admin)].
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetAllReservationsQuery(), cancellationToken)).ToDto());

    /// <summary>Rezervacije prijavljenog klijenta.</summary>
    // TODO(Identity/JWT): klijentId iz tokena umesto iz query stringa.
    [HttpGet("moje")]
    public async Task<ActionResult<IReadOnlyList<RezervacijaDto>>> GetMine(
        [FromQuery] string klijentId,
        CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetMyReservationsQuery(klijentId), cancellationToken)).ToDto());

    /// <summary>Jedna rezervacija. Bez klijentId vidi se svaka (kao administrator), sa njim samo sopstvena.</summary>
    // TODO(Identity/JWT): administrator šalje null, klijent svoj Id iz tokena; ne iz query stringa.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RezervacijaDto>> GetById(
        int id,
        [FromQuery] string? klijentId,
        CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetReservationByIdQuery(id, klijentId), cancellationToken)).ToDto());

    // TODO(Identity/JWT): klijentId iz tokena umesto iz query stringa.
    [HttpPost]
    public async Task<ActionResult<CreatedDto>> Create(
        CreateRezervacijaRequest request,
        [FromQuery] string klijentId,
        CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(klijentId), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedDto(id));
    }

    /// <summary>Otkazivanje sopstvene rezervacije.</summary>
    // TODO(Identity/JWT): klijentId iz tokena umesto iz query stringa.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(
        int id,
        [FromQuery] string klijentId,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelReservationCommand(id, klijentId), cancellationToken);
        return NoContent();
    }
}
