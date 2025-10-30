using Application.Common.Interfaces;
using Domain.Enums;
using Mediator;

namespace Application.AccountTransactions.Commands;

public sealed record AccountTransferFundsCommand : AccountTransactionBase, IRequest
{
    public int AccountId { get; set; }

    public double Amount { get; init; }

    public string ToAccountNumber { get; init; }
}

public sealed class AccountTransferFundsCommandHandler : IRequestHandler<AccountTransferFundsCommand>
{
    private readonly IRabbitMqSenderService _rabbitMqSenderService;

    public AccountTransferFundsCommandHandler(IRabbitMqSenderService rabbitMqSenderService)
    {
        _rabbitMqSenderService = rabbitMqSenderService;
    }

    public async ValueTask<Unit> Handle(AccountTransferFundsCommand request, CancellationToken cancellationToken)
    {
        await _rabbitMqSenderService.SendAccountTransactionChannelAsync(request with { TransactionType = TransactionTypes.Transfer }, cancellationToken);

        return Unit.Value;
    }
}
