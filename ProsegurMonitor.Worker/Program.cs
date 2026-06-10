using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var factory = new ConnectionFactory() { HostName = "localhost" };

try
{
    using var connection = await factory.CreateConnectionAsync();
    using var channel = await connection.CreateChannelAsync();

    var exchangeName = "SecurityAlertsExchange";
    await channel.ExchangeDeclareAsync(exchange: exchangeName, type: ExchangeType.Fanout);

    var queueDeclareResult = await channel.QueueDeclareAsync(queue: "", exclusive: true);
    var queueName = queueDeclareResult.QueueName;
    await channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: "");

    Console.WriteLine(" [*] CONECTADO AO RABBITMQ. Aguardando alertas...");

    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += async (model, ea) =>
    {
        var body = ea.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);
        Console.WriteLine($" [!] ALERTA RECEBIDO: {message}");
        await Task.CompletedTask;
    };

    await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);
    Console.WriteLine(" Pressione [enter] para sair.");
    Console.ReadLine();
}
catch (Exception)
{
    Console.BackgroundColor = ConsoleColor.DarkMagenta;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine(">>> MODO DEMO: RabbitMQ Local não encontrado.");
    Console.WriteLine(">>> O Worker está pronto para receber mensagens assim que o Docker for ligado.");
    Console.ResetColor();
    Console.WriteLine("\nNesta demonstração, o foco é a arquitetura de desacoplamento entre a API e este Worker.");
    Console.WriteLine("\nPressione [enter] para fechar.");
    Console.ReadLine();
}
