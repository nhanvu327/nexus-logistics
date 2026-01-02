// NexusLogistics.Infrastructure/Persistence/Configurations/ShipmentConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusLogistics.Domain.Entities;

namespace NexusLogistics.Infrastructure.Persistence.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
  public void Configure(EntityTypeBuilder<Shipment> builder)
  {
    builder.HasKey(s => s.Id);

    builder.Property(s => s.TrackingNumber)
        .IsRequired()
        .HasMaxLength(50);

    // Indexing for faster search
    builder.HasIndex(s => s.TrackingNumber)
        .IsUnique();

    // Mapping the Value Object (Address) to columns in the Shipment table
    // This is called "Owned Entity"
    builder.OwnsOne(s => s.Destination, navigationBuilder =>
    {
      navigationBuilder.Property(a => a.Street).HasColumnName("Dest_Street").HasMaxLength(100);
      navigationBuilder.Property(a => a.City).HasColumnName("Dest_City").HasMaxLength(50);
      navigationBuilder.Property(a => a.State).HasColumnName("Dest_State").HasMaxLength(50);
      navigationBuilder.Property(a => a.ZipCode).HasColumnName("Dest_ZipCode").HasMaxLength(20);
      navigationBuilder.Property(a => a.Country).HasColumnName("Dest_Country").HasMaxLength(50);
    });
  }
}