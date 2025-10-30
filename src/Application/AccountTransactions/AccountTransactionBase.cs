using Domain.Enums;

namespace Application.AccountTransactions;

public record AccountTransactionBase
{
    public TransactionTypes TransactionType { get; init; }
}
