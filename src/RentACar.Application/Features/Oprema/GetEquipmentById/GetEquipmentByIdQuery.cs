using MediatR;
using RentACar.Domain.Entities;

namespace RentACar.Application.Features.Oprema.GetEquipmentById;

public record GetEquipmentByIdQuery(int Id) : IRequest<DodatnaOprema>;
