using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ProsegurMonitor.Application.Common.Interfaces;
using ProsegurMonitor.Domain.Entities;
using RabbitMQ.Client;

namespace ProsegurMonitor.Infrastructure.Messaging;

public class RabbitMQClient : IMessageBusClient, IDisposable
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly string _exchangeName = "SecurityAlertsExchange";
    private readonly bool _isMockMode = false;

    public RabbitMQClient(IConfiguration configuration)
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };

        try
        {
            // Tenta conectar. Se falhar em 2 segundos, entra em modo Simulação
            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
            _channel.ExchangeDeclareAsync(exchange: _exchangeName, type: ExchangeType.Fanout).GetAwaiter().GetResult();

            Console.WriteLine("--> Conectado ao RabbitMQ LOCAL");
        }
        catch (Exception)
        {
            _isMockMode = true;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--> MODO SIMULAÇÃO ATIVADO: RabbitMQ não detectado. Usando Mock para a demonstração.");
            Console.ResetColor();
        }
    }

    public void PublishSecurityAlert(SecurityAlert alert)
    {
        var message = JsonSerializer.Serialize(alert);

        if (_isMockMode)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[SIMULADOR RABBITMQ] ALERTA PUBLICADO NO BREAK: {message}");
            Console.ResetColor();
            return;
        }

        if (_connection != null && _connection.IsOpen)
        {
            var body = System.Text.Encoding.UTF8.GetBytes(message);
            _channel!.BasicPublishAsync(exchange: _exchangeName, routingKey: "", body: body).GetAwaiter().GetResult();
            Console.WriteLine($"--> Alerta enviado para o RabbitMQ: {message}");
        }
    }

    public void Dispose()
    {
        if (!_isMockMode)
        {
            _channel?.CloseAsync().GetAwaiter().GetResult();
            _connection?.CloseAsync().GetAwaiter().GetResult();
        }
    }
}
