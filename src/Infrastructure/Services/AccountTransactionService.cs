using Application.AccountTransactions;
using Application.AccountTransactions.Commands;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Infrastructure.Services;

//DoTo db transactions 
public class AccountTransactionService
{
    private readonly ApplicationDbContext _context;

    public AccountTransactionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task ExecuteTransactionOperationAsync(AccountTransactionBase command, string json) =>
        command.TransactionType switch
        {
            TransactionTypes.Deposit => ExcuteDeposit(json),
            TransactionTypes.Transfer => ExcuteTransfer(json),
            TransactionTypes.Withdraw => ExcuteWithdraw(json),
            _ => throw new NotImplementedException()
        };

    private async Task ExcuteDeposit(string json)
    {
        var command = JsonConvert.DeserializeObject<AccountDepositFundsCommand>(json);
        var account = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == command.AccountId);
        account.AccountAmount += command.Amount;

        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    private async Task ExcuteTransfer(string json)
    {
        var command = JsonConvert.DeserializeObject<AccountTransferFundsCommand>(json);

        var fromAccount = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == command.AccountId);
        var toAccount = await _context.Accounts.FirstOrDefaultAsync(x => x.AccountNumber == command.ToAccountNumber);

        if (fromAccount.AccountAmount < command.Amount)
        {
            //ToDO
            throw new Exception();
        }

        fromAccount.AccountAmount -= command.Amount;
        toAccount.AccountAmount += command.Amount;

        _context.Accounts.Update(fromAccount);
        _context.Accounts.Update(toAccount);

        await _context.SaveChangesAsync();
    }

    private async Task ExcuteWithdraw(string json)
    {
        var command = JsonConvert.DeserializeObject<AccountWithdrawFundsCommand>(json);

        var account = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == command.AccountId);

        if (account.AccountAmount < command.Amount)
        {
            //ToDo exceptions and middleware
            throw new Exception();
        }

        account.AccountAmount -= command.Amount;

        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }
}
