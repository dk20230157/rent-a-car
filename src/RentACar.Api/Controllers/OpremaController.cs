using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Oprema;
using RentACar.Application.Features.Oprema.GetEquipment;
using RentACar.Application.Features.Oprema.GetEquipmentById;
using RentACar.Domain.Constants;

namespace RentACar.Api.Controllers;

// Pregled opreme za prijavljene korisnike (klijent bira opremu za rezervaciju); kreiranje samo administrator.
[ApiController]
[Authorize]
[Route("api/oprema")]
public class OpremaController : ControllerBase
{
    private readonly ISender _sender;

    public OpremaController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OpremaDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetEquipmentQuery(), cancellationToken)).ToDto());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OpremaDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetEquipmentByIdQuery(id), cancellationToken)).ToDto());

    [HttpPost]
    [Authorize(Roles = Uloge.Admin)]
    public async Task<ActionResult<CreatedDto>> Create(CreateOpremaRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedDto(id));
    }
}
