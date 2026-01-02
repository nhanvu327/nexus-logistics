// NexusLogistics.Application/Shipments/Queries/GetShipmentById/GetShipmentByIdQuery.cs
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusLogistics.Application.Common.Interfaces;
using NexusLogistics.Application.Shipments.DTOs;

namespace NexusLogistics.Application.Shipments.Queries.GetShipmentById;

// 1. The Request - Returns a specific DTO (nullable)
public record GetShipmentByIdQuery(Guid Id) : IRequest<ShipmentDto?>;

// 2. The Handler
public class GetShipmentByIdQueryHandler : IRequestHandler<GetShipmentByIdQuery, ShipmentDto?>
{
  private readonly IApplicationDbContext _context;

  public GetShipmentByIdQueryHandler(IApplicationDbContext context)
  {
    _context = context;
  }

  public async Task<ShipmentDto?> Handle(GetShipmentByIdQuery request, CancellationToken cancellationToken)
  {
    // A. Fetch Entity (AsNoTracking is CRITICAL for performance on reads)
    var entity = await _context.Shipments
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

    if (entity == null) return null;

    // B. Manual Map to DTO
    // (In later labs we might use Mapster, but explicit is better for learning)
    return new ShipmentDto(
        entity.Id,
        entity.TrackingNumber,
        entity.Status.ToString(),
        $"{entity.Destination.Street}, {entity.Destination.City}, {entity.Destination.Country}",
        entity.ShipmentDate
    );
  }
}