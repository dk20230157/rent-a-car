using MediatR;

namespace RentACar.Application.Features.Kategorije.CreateCategory;

/// <summary>Kreira kategoriju vozila i vraća njen Id.</summary>
public record CreateCategoryCommand(string Naziv) : IRequest<int>;
