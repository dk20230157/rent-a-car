using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos.Nalog;

namespace RentACar.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/nalog")]
public class NalogController : ControllerBase
{
    private readonly ISender _sender;

    public NalogController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("registracija")]
    public async Task<ActionResult<RegistrovanKlijentDto>> Register(RegistracijaRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(), cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new RegistrovanKlijentDto(id, request.Email));
    }

    [HttpPost("prijava")]
    public async Task<ActionResult<TokenDto>> Login(PrijavaRequest request, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(request.ToCommand(), cancellationToken));
}
