using MediatR;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Vozila;
using RentACar.Application.Features.Vozila.DeleteVehicle;
using RentACar.Application.Features.Vozila.GetVehicleById;
using RentACar.Application.Features.Vozila.GetVehicles;

namespace RentACar.Api.Controllers;

[ApiController]
[Route("api/vozila")]
public class VozilaController : ControllerBase
{
    private readonly ISender _sender;

    public VozilaController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>Pregled i pretraga: npr. /api/vozila?kategorijaId=1&amp;slobodnoOd=2026-12-20&amp;slobodnoDo=2026-12-23</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VoziloDto>>> GetAll(
        [FromQuery] int? kategorijaId,
        [FromQuery] DateOnly? slobodnoOd,
        [FromQuery] DateOnly? slobodnoDo,
        CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetVehiclesQuery(kategorijaId, slobodnoOd, slobodnoDo), cancellationToken)).ToDto());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VoziloDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetVehicleByIdQuery(id), cancellationToken)).ToDto());

    [HttpPost]
    public async Task<ActionResult<CreatedDto>> Create(VoziloRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCreateCommand(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedDto(id));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, VoziloRequest request, CancellationToken cancellationToken)
    {
        await _sender.Send(request.ToUpdateCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteVehicleCommand(id), cancellationToken);
        return NoContent();
    }
}
