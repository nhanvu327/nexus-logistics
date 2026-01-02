// NexusLogistics.API/Infrastructure/GlobalExceptionHandler.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NexusLogistics.Application.Common.Exceptions;

namespace NexusLogistics.API.Infrastructure;

public class GlobalExceptionHandler : IExceptionHandler
{
  private readonly ILogger<GlobalExceptionHandler> _logger;

  public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
  {
    _logger = logger;
  }

  public async ValueTask<bool> TryHandleAsync(
      HttpContext httpContext,
      Exception exception,
      CancellationToken cancellationToken)
  {
    _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

    var problemDetails = new ProblemDetails
    {
      Instance = httpContext.Request.Path
    };

    if (exception is ValidationException validationEx)
    {
      httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
      problemDetails.Title = "Validation Error";
      problemDetails.Status = StatusCodes.Status400BadRequest;
      problemDetails.Detail = "One or more validation errors occurred.";

      // Add the specific validation errors to the 'extensions' part of the JSON
      problemDetails.Extensions["errors"] = validationEx.Errors;
    }
    else
    {
      // Fallback for unexpected errors (500)
      httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
      problemDetails.Title = "Server Error";
      problemDetails.Status = StatusCodes.Status500InternalServerError;
      problemDetails.Detail = "An internal server error has occurred.";
    }

    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
    return true; // Mark exception as handled
  }
}