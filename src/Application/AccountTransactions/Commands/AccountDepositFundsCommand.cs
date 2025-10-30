using Application.Common.Interfaces;
using Domain.Enums;
using Mediator;

namespace Application.AccountTransactions.Commands;

public sealed record AccountDepositFundsCommand : AccountTransactionBase, IRequest
{
    public int AccountId { get; init; }

    public double Amount { get; init; }
}

public sealed class AccountDepositFundsCommandHandler : IRequestHandler<AccountDepositFundsCommand>
{
    private readonly IRabbitMqSenderService _rabbitMqSenderService;

    public AccountDepositFundsCommandHandler(IRabbitMqSenderService rabbitMqSenderService)
    {
        _rabbitMqSenderService = rabbitMqSenderService;
    }

    public async ValueTask<Unit> Handle(AccountDepositFundsCommand request, CancellationToken cancellationToken)
    {
        await _rabbitMqSenderService.SendAccountTransactionChannelAsync(request with { TransactionType = TransactionTypes.Deposit }, cancellationToken);

        return Unit.Value;
    }
}
