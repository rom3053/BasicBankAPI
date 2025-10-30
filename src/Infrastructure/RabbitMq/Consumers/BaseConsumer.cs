using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Infrastructure.RabbitMq.Consumers;

public abstract class BaseConsumer<T> : IDisposable where T : BaseConsumer<T>
{
    protected readonly RabbitMqConnectionFactory _rabbitMqConnectionFactory;
    protected readonly IServiceScopeFactory _serviceScopeFactory;
    protected readonly ILogger<T> _logger;

    protected IConnection? _connection { get; set; }
    protected IChannel? _channel { get; set; }
    protected string? _consumerTag { get; set; }

    public BaseConsumer(RabbitMqConnectionFactory rabbitMqConnectionFactory,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<T> logger)
    {
        _rabbitMqConnectionFactory = rabbitMqConnectionFactory;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;

        _connection = _rabbitMqConnectionFactory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
    }

    public abstract Task ConsumeAsync(CancellationToken cancellationToken = default);

    public virtual async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (_channel != null && _connection != null)
        {
            await _channel?.BasicCancelAsync(_consumerTag, cancellationToken: cancellationToken);
            await _channel?.CloseAsync(cancellationToken: cancellationToken);
            await _connection?.CloseAsync(cancellationToken: cancellationToken);
        }
    }

    public virtual void Dispose()
    {
        _channel?.CloseAsync().GetAwaiter().GetResult();
        _channel?.Dispose();
        _connection?.CloseAsync().GetAwaiter().GetResult();
        _connection?.Dispose();
    }

    protected T ReceivedMessage<T>(BasicDeliverEventArgs ea)
    {
        var body = ea.Body.ToArray();
        var message = System.Text.Encoding.UTF8.GetString(body);

        try
        {
            var result = JsonConvert.DeserializeObject<T>(message);
            _logger.LogInformation(message);
            return result;
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected string ReceivedMessageRaw(BasicDeliverEventArgs ea)
    {
        var body = ea.Body.ToArray();
        var message = System.Text.Encoding.UTF8.GetString(body);

        return message;
    }
}
