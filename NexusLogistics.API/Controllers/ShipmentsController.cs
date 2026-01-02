// NexusLogistics.API/Controllers/ShipmentsController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusLogistics.Application.Shipments.Commands.CreateShipment;
using NexusLogistics.Application.Shipments.Queries.GetShipmentById;

namespace NexusLogistics.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
  private readonly IMediator _mediator;

  public ShipmentsController(IMediator mediator)
  {
    _mediator = mediator;
  }

  [HttpPost]
  public async Task<IActionResult> Create(CreateShipmentCommand command)
  {
    // We just throw the command at MediatR. 
    // We don't know WHO handles it, we just know it returns a Guid.
    var id = await _mediator.Send(command);
    return CreatedAtAction(nameof(GetById), new { id }, id);
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetById(Guid id)
  {
    var query = new GetShipmentByIdQuery(id);
    var result = await _mediator.Send(query);

    if (result == null)
      return NotFound();

    return Ok(result);
  }
}