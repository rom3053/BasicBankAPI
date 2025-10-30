namespace Application.Common.Interfaces;

public interface IRabbitMqSenderService
{
    Task SendAccountTransactionChannelAsync(object message, CancellationToken cancellationToken = default);
}
