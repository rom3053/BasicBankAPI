using Application.Accounts.Commands.CreateAccountCommand;
using Application.Accounts.Commands.UpdateAccountCommand;
using Application.Accounts.Dtos;
using Domain.Entities;

namespace Application.Common.Extensions.Mappings;

public static class AccountMappingExtension
{
    public static IQueryable<AccountDto> MapToAccountDto(
        this IQueryable<Account> queryable)
    {
        return queryable.Select(x => x.MapToAccountDto());
    }

    public static AccountDto MapToAccountDto(this Account account)
    {
        return new AccountDto
        {
            Amount = account.AccountAmount,
            AccountNumber = account.AccountNumber,
            Id = account.Id,
        };
    }

    public static CreateAccountDto MapToCreateAccountDto(this CreateAccountCommand command)
    {
        return new CreateAccountDto
        {
            AccountNumber = command.AccountNumber,
            AccountAmount = command.AccountAmount,
        };
    }

    public static UpdateAccountDto MapToUpdateAccountDto(this UpdateAccountCommand command)
    {
        return new UpdateAccountDto
        {
            AccountNumber = command.AccountNumber,
            AccountAmount = command.AccountAmount,
        };
    }

    public static Account MapToAccount(this CreateAccountDto dto)
    {
        return new Account
        {
            AccountNumber = dto.AccountNumber,
            AccountAmount = dto.AccountAmount,
        };
    }
}
