using Application.Common.Interfaces;
using Mediator;

namespace Application.Accounts.Commands.DeleteAccountCommand;

public record DeleteAccountCommand : IRequest
{
    public int Id { get; set; }
}

public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand>
{
    private readonly IAccountService _accountService;

    public DeleteAccountCommandHandler(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public async ValueTask<Unit> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        await _accountService.DeleteAsync(request.Id);

        return Unit.Value;
    }
}
