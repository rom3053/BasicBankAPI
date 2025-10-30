using Application.AccountTransactions;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Infrastructure.RabbitMq.Consumers;

public sealed class AccountTransactionsConsumer : BaseConsumer<AccountTransactionsConsumer>
{
    public AccountTransactionsConsumer(RabbitMqConnectionFactory rabbitMqConnectionFactory, 
        IServiceScopeFactory serviceScopeFactory, 
        ILogger<AccountTransactionsConsumer> logger) : base(rabbitMqConnectionFactory, serviceScopeFactory, logger)
    {
    }

    public override async Task ConsumeAsync(CancellationToken cancellationToken = default)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var accountTransactionService = scope.ServiceProvider.GetRequiredService<AccountTransactionService>();

            var message = ReceivedMessage<AccountTransactionBase>(ea);
            var rawMessage = ReceivedMessageRaw(ea);
            await accountTransactionService.ExecuteTransactionOperationAsync(message, rawMessage);

            await _channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        _consumerTag = await _channel.BasicConsumeAsync(
            queue: RabbitMqQueueNames.AccountTransactionQueue,
            autoAck: false,
            consumer: consumer
        );
        await Task.CompletedTask;
    }
}
