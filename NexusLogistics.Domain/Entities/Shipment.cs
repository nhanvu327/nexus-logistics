// NexusLogistics.Domain/Entities/Shipment.cs
using NexusLogistics.Domain.Common;
using NexusLogistics.Domain.ValueObjects;

namespace NexusLogistics.Domain.Entities;

public enum ShipmentStatus
{
  Created,
  PickedUp,
  InTransit,
  Delivered,
  Cancelled
}

public class Shipment : BaseEntity
{
  // 1. Private Setters: No one outside this class can randomly change values.
  public string TrackingNumber { get; private set; }
  public DateTime ShipmentDate { get; private set; }
  public ShipmentStatus Status { get; private set; }

  // Complex Type (Value Object)
  public Address Destination { get; private set; }

  // Constructor required by EF Core (can be private)
  private Shipment() { }

  // 2. Public Constructor for creation
  public Shipment(string trackingNumber, Address destination, DateTime shipmentDate)
  {
    if (string.IsNullOrWhiteSpace(trackingNumber))
      throw new ArgumentException("Tracking number cannot be empty.");

    TrackingNumber = trackingNumber;
    Destination = destination;
    ShipmentDate = shipmentDate;
    Status = ShipmentStatus.Created;
  }

  // 3. Domain Methods: This is the ONLY way to change state
  public void ProcessPickup()
  {
    if (Status != ShipmentStatus.Created)
    {
      throw new InvalidOperationException("Shipment cannot be picked up unless it is in 'Created' state.");
    }
    Status = ShipmentStatus.PickedUp;
    // Logic: Send email, notify driver, etc. could be triggered here via events.
  }

  public void CompleteDelivery()
  {
    if (Status == ShipmentStatus.Cancelled)
      throw new InvalidOperationException("Cannot deliver a cancelled shipment.");

    Status = ShipmentStatus.Delivered;
  }
}