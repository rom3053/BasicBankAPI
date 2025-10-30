using RabbitMQ.Client;

namespace Infrastructure.RabbitMq;

public static class RabbitMqChannelExtensions
{
    public static void DeclareQueue(this IChannel channel,
        string name,
        bool durable = true,
        bool exclusive = false,
        bool autoDelete = false,
        IDictionary<string, object>? arguments = null)
    {
        channel.QueueDeclareAsync(
            queue: name,
            durable: durable,
            exclusive: exclusive,
            autoDelete: autoDelete,
            arguments: arguments ?? new Dictionary<string, object>()).GetAwaiter().GetResult();
    }
}