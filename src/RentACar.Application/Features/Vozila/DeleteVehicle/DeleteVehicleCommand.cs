using MediatR;

namespace RentACar.Application.Features.Vozila.DeleteVehicle;

public record DeleteVehicleCommand(int Id) : IRequest;
