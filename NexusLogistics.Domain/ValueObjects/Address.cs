// NexusLogistics.Domain/ValueObjects/Address.cs
namespace NexusLogistics.Domain.ValueObjects;

// "record" types in C# are perfect for Value Objects (immutable by default)
public record Address(string Street, string City, string State, string ZipCode, string Country);