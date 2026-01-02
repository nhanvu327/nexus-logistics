// NexusLogistics.Application/Shipments/Commands/CreateShipment/CreateShipmentCommandValidator.cs
using FluentValidation;

namespace NexusLogistics.Application.Shipments.Commands.CreateShipment;

public class CreateShipmentCommandValidator : AbstractValidator<CreateShipmentCommand>
{
  public CreateShipmentCommandValidator()
  {
    RuleFor(x => x.TrackingNumber)
        .NotEmpty().WithMessage("Tracking Number is required.")
        .MaximumLength(50).WithMessage("Tracking Number must not exceed 50 characters.");

    RuleFor(x => x.ZipCode)
        .NotEmpty()
        .Matches(@"^\d{5}(-\d{4})?$").WithMessage("ZipCode must be a valid US format (e.g. 12345 or 12345-6789).");

    RuleFor(x => x.ShipmentDate)
        .GreaterThan(DateTime.UtcNow).WithMessage("Shipment Date must be in the future.");

    RuleFor(x => x.City)
        .NotEmpty();

    RuleFor(x => x.Country)
        .NotEmpty();
  }
}