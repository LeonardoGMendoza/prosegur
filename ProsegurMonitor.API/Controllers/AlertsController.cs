using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProsegurMonitor.Application.Alerts.Commands;

namespace ProsegurMonitor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AlertsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAlert([FromBody] CreateAlertCommand command)
    {
        await _mediator.Send(command);
        return Accepted();
    }
}
