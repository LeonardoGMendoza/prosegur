using MediatR;
using ProsegurMonitor.Application.Common.Interfaces;
using ProsegurMonitor.Domain.Entities;

namespace ProsegurMonitor.Application.Alerts.Commands;

public record CreateAlertCommand(string DeviceId, string AlertType, int Severity, string Location, string Message) : IRequest;

public class CreateAlertHandler : IRequestHandler<CreateAlertCommand>
{
    private readonly IMessageBusClient _messageBusClient;

    public CreateAlertHandler(IMessageBusClient messageBusClient)
    {
        _messageBusClient = messageBusClient;
    }

    public Task Handle(CreateAlertCommand request, CancellationToken cancellationToken)
    {
        var alert = new SecurityAlert
        {
            DeviceId = request.DeviceId,
            AlertType = request.AlertType,
            Severity = request.Severity,
            Location = request.Location,
            Message = request.Message
        };

        // Simular lógica de negócio adicional aqui se necessário
        
        _messageBusClient.PublishSecurityAlert(alert);

        return Task.CompletedTask;
    }
}
