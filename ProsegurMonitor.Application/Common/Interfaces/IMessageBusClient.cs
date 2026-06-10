using ProsegurMonitor.Domain.Entities;

namespace ProsegurMonitor.Application.Common.Interfaces;

public interface IMessageBusClient
{
    void PublishSecurityAlert(SecurityAlert alert);
}
