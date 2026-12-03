using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos.Nalog;

namespace RentACar.Api.Controllers;

// Gost se registruje i prijavljuje, pa ove rute ne traže token.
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

    /// <summary>Registracija novog klijenta (uloga Klijent). Posle registracije klijent se prijavljuje.</summary>
    [HttpPost("registracija")]
    public async Task<ActionResult<RegistrovanKlijentDto>> Register(RegistracijaRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(), cancellationToken);

        // 201 bez Location: API nema rutu za čitanje naloga (plan je ne predviđa), a za dalji rad služi prijava.
        return StatusCode(StatusCodes.Status201Created, new RegistrovanKlijentDto(id, request.Email));
    }

    /// <summary>Prijava; vraća JWT koji se šalje kao "Authorization: Bearer {token}".</summary>
    [HttpPost("prijava")]
    public async Task<ActionResult<TokenDto>> Login(PrijavaRequest request, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(request.ToCommand(), cancellationToken));
}
