using MediatR;
using Microsoft.AspNetCore.Mvc;
using RentACar.Application.Dtos;
using RentACar.Application.Dtos.Kategorije;
using RentACar.Application.Features.Kategorije.DeleteCategory;
using RentACar.Application.Features.Kategorije.GetCategories;
using RentACar.Application.Features.Kategorije.GetCategoryById;

namespace RentACar.Api.Controllers;

[ApiController]
[Route("api/kategorije")]
public class KategorijeController : ControllerBase
{
    private readonly ISender _sender;

    public KategorijeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<KategorijaDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetCategoriesQuery(), cancellationToken)).ToDto());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<KategorijaDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok((await _sender.Send(new GetCategoryByIdQuery(id), cancellationToken)).ToDto());

    [HttpPost]
    public async Task<ActionResult<CreatedDto>> Create(CreateKategorijaRequest request, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(request.ToCommand(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new CreatedDto(id));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteCategoryCommand(id), cancellationToken);
        return NoContent();
    }
}
