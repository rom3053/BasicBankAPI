using Infrastructure.RabbitMq.Consumers;

namespace BasicBankAPI.HostedServices.AccountTransactions;

public sealed class AccountTransactionsConsumerHostedService : IHostedService, IDisposable
{
    private readonly AccountTransactionsConsumer _accountTransactionsConsumer;
    private readonly ILogger<AccountTransactionsConsumerHostedService> _logger;

    public AccountTransactionsConsumerHostedService(AccountTransactionsConsumer accountTransactionsConsumer,
        ILogger<AccountTransactionsConsumerHostedService> logger)
    {
        _accountTransactionsConsumer = accountTransactionsConsumer;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("AccountTransactionsConsumerHostedService running at: {time}", DateTimeOffset.Now);

            await _accountTransactionsConsumer.ConsumeAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogInformation("AccountTransactionsConsumerHostedService service is stopping due to cancellation: {message}", ex.Message);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation(message: "AccountTransactionsConsumerHostedService is stopping");
        if (_accountTransactionsConsumer is not null)
            await _accountTransactionsConsumer.StopAsync();
    }

    public void Dispose()
    {
        _accountTransactionsConsumer.Dispose();
    }
}
