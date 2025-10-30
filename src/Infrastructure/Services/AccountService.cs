using Application.Accounts.Dtos;
using Application.Common.Extensions.Mappings;
using Application.Common.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly ApplicationDbContext _context;

    public AccountService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AccountDto> CreateAsync(CreateAccountDto dto)
    {
        var entity = dto.MapToAccount();

        await _context.Accounts.AddAsync(entity);
        await _context.SaveChangesAsync();

        return entity.MapToAccountDto();
    }

    public async Task<AccountDto> UpdateAsync(int id, UpdateAccountDto dto)
    {
        var entity = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
        {
            throw new Exception();
        }

        entity.AccountNumber = dto.AccountNumber;
        entity.AccountAmount = dto.AccountAmount;

        _context.Accounts.Update(entity);
        await _context.SaveChangesAsync();

        return entity.MapToAccountDto();
    }


    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);
        _context.Accounts.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
