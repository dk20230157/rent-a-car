using MediatR;

namespace RentACar.Application.Features.Kategorije.DeleteCategory;

public record DeleteCategoryCommand(int Id) : IRequest;
