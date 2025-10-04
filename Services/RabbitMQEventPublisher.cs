namespace UserRegistration.API.Services;

using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

public class RabbitMQEventPublisher : IEventPublisher
{
    private readonly IConnection _connection;
    private readonly ILogger<RabbitMQEventPublisher> _logger;

    public RabbitMQEventPublisher(IConnection connection, ILogger<RabbitMQEventPublisher> logger)
    {
        _connection = connection;
        _logger = logger;
    }

    public void PublishUserRegistered(DTOs.UserRegisteredEvent userEvent)
    {
        // Utiliser la nouvelle API avec IChannel
        using var channel = _connection.CreateModel();
        channel.QueueDeclare(queue: "user_registered",durable: true, exclusive: false, autoDelete: false, arguments: null);

        var message = JsonSerializer.Serialize(userEvent);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.BasicPublish(exchange: string.Empty, routingKey: "user_registered", basicProperties: properties, body: body);

        _logger.LogInformation($"✅ Événement publié: User {userEvent.Email} registered (ID: {userEvent.UserId})");
    }
}