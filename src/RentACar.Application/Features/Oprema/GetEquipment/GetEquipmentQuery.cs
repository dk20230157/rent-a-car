using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Oprema.GetEquipment;

public record GetEquipmentQuery : IRequest<IReadOnlyList<DodatnaOprema>>;
