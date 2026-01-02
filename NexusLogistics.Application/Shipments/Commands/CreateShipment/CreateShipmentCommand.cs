// NexusLogistics.Application/Shipments/Commands/CreateShipment/CreateShipmentCommand.cs
using MediatR;
using NexusLogistics.Application.Common.Interfaces;
using NexusLogistics.Domain.Entities;
using NexusLogistics.Domain.ValueObjects;

namespace NexusLogistics.Application.Shipments.Commands.CreateShipment;

// 1. The Request (Input) - Returns a Guid (the new ID)
public record CreateShipmentCommand(
    string TrackingNumber,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country,
    DateTime ShipmentDate
) : IRequest<Guid>;

// 2. The Handler (Logic)
public class CreateShipmentCommandHandler : IRequestHandler<CreateShipmentCommand, Guid>
{
  private readonly IApplicationDbContext _context;

  public CreateShipmentCommandHandler(IApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<Guid> Handle(CreateShipmentCommand request, CancellationToken cancellationToken)
  {
    // A. Construct Value Objects
    var address = new Address(
        request.Street,
        request.City,
        request.State,
        request.ZipCode,
        request.Country
    );

    // B. Create Entity
    var entity = new Shipment(request.TrackingNumber, address, request.ShipmentDate);

    // C. Add to Context
    _context.Shipments.Add(entity);

    // D. Save (This generates the SQL INSERT)
    await _context.SaveChangesAsync(cancellationToken);

    // E. Return ID
    return entity.Id;
  }
}