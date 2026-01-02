namespace NexusLogistics.Application.Shipments.DTOs;

public record ShipmentDto(
    Guid Id,
    string TrackingNumber,
    string Status,
    string DestinationAddress,
    DateTime ShipmentDate
);