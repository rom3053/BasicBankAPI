using Application.Accounts.Dtos;

namespace Application.Common.Interfaces;

public interface IAccountService
{
    Task<AccountDto> CreateAsync(CreateAccountDto dto);

    Task<AccountDto> UpdateAsync(int id, UpdateAccountDto dto);

    Task DeleteAsync(int id);
}
