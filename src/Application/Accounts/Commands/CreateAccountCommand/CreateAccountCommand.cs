using Application.Accounts.Dtos;
using Application.Common.Extensions.Mappings;
using Application.Common.Interfaces;
using Mediator;

namespace Application.Accounts.Commands.CreateAccountCommand;

public record CreateAccountCommand : IRequest<AccountDto>
{
    public required string AccountNumber { get; set; }

    public double AccountAmount { get; set; }
}

public class CreateAccountCommandHanlder : IRequestHandler<CreateAccountCommand, AccountDto>
{
    private readonly IAccountService _accountService;

    public CreateAccountCommandHanlder(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public async ValueTask<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var dto = request.MapToCreateAccountDto();
        var result = await _accountService.CreateAsync(dto);

        return result;
    }
}
