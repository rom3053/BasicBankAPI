using Application.Accounts.Commands.CreateAccountCommand;
using Application.Accounts.Commands.DeleteAccountCommand;
using Application.Accounts.Commands.UpdateAccountCommand;
using Application.Accounts.Queries.GetAccountByIdQuery;
using Application.Accounts.Queries.GetAccountsWithPagingQuery;
using Microsoft.AspNetCore.Mvc;

namespace BasicBankAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountsController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetAccountsWithPagingQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await Mediator.Send(new GetAccountByIdQuery { Id = id });
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateAccountCommand command)
    {
        var result = await Mediator.Send(command with { Id = id });
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await Mediator.Send(new DeleteAccountCommand { Id = id });
        return Ok();
    }
}
