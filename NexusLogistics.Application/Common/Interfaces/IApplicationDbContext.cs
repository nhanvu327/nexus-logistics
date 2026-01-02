// NexusLogistics.Application/Common/Interfaces/IApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using NexusLogistics.Domain.Entities;

namespace NexusLogistics.Application.Common.Interfaces;

public interface IApplicationDbContext
{
  DbSet<Shipment> Shipments { get; }
  Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}