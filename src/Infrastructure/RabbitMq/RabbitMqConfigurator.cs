using Infrastructure.Configurations.RabbitMq;
using RabbitMQ.Client;

namespace Infrastructure.RabbitMq;

public sealed class RabbitMqConfigurator
{
    private readonly RabbitMqConfig _options;

    public RabbitMqConfigurator(RabbitMqConfig options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options), "RabbitMqOptions cannot be null");
    }

    public async Task ConfigureQueuesAsync(Action<IChannel> configure)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            UserName = _options.UserName,
            Password = _options.Password,
            Port = _options.Port,
            VirtualHost = _options.VirtualHost
        };


        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        configure(channel);
    }
}
