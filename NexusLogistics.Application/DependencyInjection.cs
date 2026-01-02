using System.Reflection;
using FluentValidation; // Add this
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NexusLogistics.Application.Common.Behaviors; // Add this

namespace NexusLogistics.Application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    // 1. Register Validators (Scans assembly for AbstractValidator implementations)
    services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

    // 2. Register MediatR
    services.AddMediatR(cfg =>
    {
      cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

      // 3. Register the Pipeline Behavior
      cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    });

    return services;
  }
}