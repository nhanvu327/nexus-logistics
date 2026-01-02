// NexusLogistics.Infrastructure/Persistence/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using NexusLogistics.Domain.Entities;
using NexusLogistics.Application.Common.Interfaces;

namespace NexusLogistics.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
  {
  }

  public DbSet<Shipment> Shipments { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // This magic line finds all classes implementing IEntityTypeConfiguration 
    // in this assembly (like ShipmentConfiguration) and applies them.
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

    base.OnModelCreating(modelBuilder);
  }
}