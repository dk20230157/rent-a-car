using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos.Klijenti;
using RentACar.Domain.Constants;

namespace RentACar.Api.Controllers;

[ApiController]
[Authorize(Roles = Uloge.Admin)]
[Route("api/klijenti")]
public class KlijentiController : ControllerBase
{
    private readonly ISender _sender;

    public KlijentiController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPut("{id}/student")]
    public async Task<IActionResult> SetStudentStatus(
        string id,
        StudentStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _sender.Send(request.ToCommand(id), cancellationToken);
        return NoContent();
    }
}
