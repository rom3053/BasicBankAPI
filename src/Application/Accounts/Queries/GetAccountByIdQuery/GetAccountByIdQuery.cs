using Application.Accounts.Dtos;
using Application.Common.Extensions.Mappings;
using Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Application.Accounts.Queries.GetAccountByIdQuery;

public sealed class GetAccountByIdQuery : IRequest<AccountDto>
{
    public int Id { get; set; }
}

public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDto>
{
    private readonly IApplicationDbContext _context;

    public GetAccountByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<AccountDto> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _context.Accounts.AsNoTracking()
            .Where(x => x.Id == request.Id)
            .MapToAccountDto()
            .FirstOrDefaultAsync();

        if (dto == null)
        {
            throw new Exception();
        }

        return dto;
    }
}