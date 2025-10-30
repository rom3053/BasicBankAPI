using Application.Accounts.Dtos;
using Application.Common.Dtos;
using Application.Common.Extensions.Mappings;
using Application.Common.Interfaces;
using Mediator;

namespace Application.Accounts.Queries.GetAccountsWithPagingQuery;

public sealed record GetAccountsWithPagingQuery : IRequest<PaginatedList<AccountDto>>
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}

public class GetAccountsWithPagingQueryHanlder : IRequestHandler<GetAccountsWithPagingQuery, PaginatedList<AccountDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAccountsWithPagingQueryHanlder(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PaginatedList<AccountDto>> Handle(GetAccountsWithPagingQuery request, CancellationToken cancellationToken)
    {
        var result = await _context.Accounts
            .MapToAccountDto()
            .PaginatedListAsync(request.PageNumber, request.PageSize);

        return result;
    }
}
