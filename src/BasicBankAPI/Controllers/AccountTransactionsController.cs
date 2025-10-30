using Application.AccountTransactions.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BasicBankAPI.Controllers;

[Route("api/Accounts/{id:int}")]
[ApiController]
public class AccountTransactionsController : ApiControllerBase
{
    [HttpPost("deposit")]
    public async Task<IActionResult> DepositAsync([FromRoute] int id, [FromBody] AccountDepositFundsCommand request)
    {
        await Mediator.Send(request with { AccountId = id});
        
        return Ok();
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> TransferAsync([FromRoute] int id, [FromBody] AccountTransferFundsCommand request)
    {
        await Mediator.Send(request with { AccountId = id });

        return Ok();
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> WithdrawAsync([FromRoute] int id, [FromBody] AccountWithdrawFundsCommand request)
    {
        await Mediator.Send(request with { AccountId = id });

        return Ok();
    }
}
