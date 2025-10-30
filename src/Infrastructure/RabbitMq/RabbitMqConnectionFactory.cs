using Infrastructure.Configurations.RabbitMq;
using RabbitMQ.Client;

namespace Infrastructure.RabbitMq;

public sealed class RabbitMqConnectionFactory
{
    private readonly ConnectionFactory _connectionFactory;
    private readonly RabbitMqConfig _rabbitMqOptions;

    public RabbitMqConnectionFactory(RabbitMqConfig rabbitMqOptions)
    {
        _rabbitMqOptions = rabbitMqOptions;
        _connectionFactory = new ConnectionFactory()
        {
            HostName = _rabbitMqOptions.HostName,
            UserName = _rabbitMqOptions.UserName,
            Password = _rabbitMqOptions.Password,
        };

    }

    public async Task<IConnection> CreateConnectionAsync()
    {
        return await _connectionFactory.CreateConnectionAsync();
    }
}
