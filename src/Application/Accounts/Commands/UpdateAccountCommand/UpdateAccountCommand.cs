using Application.Accounts.Dtos;
using Application.Common.Extensions.Mappings;
using Application.Common.Interfaces;
using Mediator;

namespace Application.Accounts.Commands.UpdateAccountCommand;

public sealed record UpdateAccountCommand : IRequest<AccountDto>
{
    public int Id { get; init; }

    public required string AccountNumber { get; init; }

    public double AccountAmount { get; init; }
}

public sealed class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, AccountDto>
{
    private readonly IAccountService _accountService;

    public UpdateAccountCommandHandler(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public async ValueTask<AccountDto> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        var dto = request.MapToUpdateAccountDto();

        var result = await _accountService.UpdateAsync(request.Id, dto);

        return result;
    }
}