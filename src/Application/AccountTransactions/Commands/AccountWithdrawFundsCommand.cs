using Application.Common.Interfaces;
using Domain.Enums;
using Mediator;

namespace Application.AccountTransactions.Commands;

public sealed record AccountWithdrawFundsCommand : AccountTransactionBase, IRequest
{
    public int AccountId { get; set; }

    public double Amount { get; init; }
}

public sealed class AccountWithdrawFundsCommandHandler : IRequestHandler<AccountWithdrawFundsCommand>
{
    private readonly IRabbitMqSenderService _rabbitMqSenderService;

    public AccountWithdrawFundsCommandHandler(IRabbitMqSenderService rabbitMqSenderService)
    {
        _rabbitMqSenderService = rabbitMqSenderService;
    }

    public async ValueTask<Unit> Handle(AccountWithdrawFundsCommand request, CancellationToken cancellationToken)
    {
        await _rabbitMqSenderService.SendAccountTransactionChannelAsync(request with { TransactionType = TransactionTypes.Withdraw }, cancellationToken);

        return Unit.Value;
    }
}
