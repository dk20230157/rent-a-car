using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Vozila;
using RentACar.Application.Features.Vozila.DeleteVehicle;
using RentACar.Application.Features.Vozila.GetVehicleById;
using RentACar.Application.Features.Vozila.GetVehicles;
using RentACar.Domain.Constants;

namespace RentACar.Api.Controllers;

[ApiController]
[Authorize(Roles = Uloge.Admin)]
[Route("api/vozila")]
public class VozilaController : ControllerBase
{
    private readonly ISender _sender;

    public VozilaController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<VoziloDto>>> GetAll(
        [FromQuery] int? kategorijaId,
        [FromQuery] DateOnly? slobodnoOd,
        [FromQuery] DateOnly? slobodnoDo,
        CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetVehiclesQuery(kategorijaId, slobodnoOd, slobodnoDo), cancellationToken)).ToDto());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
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
