using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace Infrastructure.RabbitMq;

public class RabbitMqSenderService : IRabbitMqSenderService, IDisposable
{
    private readonly RabbitMqConnectionFactory _rabbitMqConnectionFactory;
    private readonly ILogger<RabbitMqSenderService> _logger;
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public RabbitMqSenderService(RabbitMqConnectionFactory rabbitMqConnectionFactory,
        ILogger<RabbitMqSenderService> logger)
    {
        _rabbitMqConnectionFactory = rabbitMqConnectionFactory;
        _logger = logger;

        _connection = _rabbitMqConnectionFactory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
    }


    public async Task SendAccountTransactionChannelAsync(object message, CancellationToken cancellationToken = default)
    {
        await PublishMessage(message, string.Empty, RabbitMqQueueNames.AccountTransactionQueue, cancellationToken: cancellationToken);
    }

    public void Dispose()
    {
        _connection.Dispose();
        _channel.Dispose();
    }

    private async Task PublishMessage<T>(T message, string exchangeName, string routingKey, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Publishing message to Exchange: {ExchangeName} with Routing Key: {RoutingKey}", exchangeName, routingKey);

            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));

            await _channel.BasicPublishAsync(
                exchange: exchangeName,
                routingKey: routingKey,
                mandatory: false,
                body: body);

            _logger.LogInformation("Published Message to Exchange: {ExchangeName} with Routing Key: {RoutingKey}. Message: {Message}", exchangeName, routingKey, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message to Exchange: {ExchangeName} with Routing Key: {RoutingKey}", exchangeName, routingKey);
            throw ex;
        }
    }
}
