// SecureBank.Api/Controllers/AccountsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureBank.Application.DTOs;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;
    public AccountsController(IAccountService service) => _service = service;

    [HttpPost, Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<AccountDto>> Create(CreateAccountRequest req, CancellationToken ct)
        => Ok(await _service.CreateAsync(req, ct));

    [HttpGet("{number}")]
    public async Task<ActionResult<AccountDto>> Get(string number, CancellationToken ct)
        => Ok(await _service.GetByNumberAsync(number, ct));

    [HttpPost("transfer")]
    public async Task<ActionResult<TransactionDto>> Transfer(TransferRequest req, CancellationToken ct)
        => Ok(await _service.TransferAsync(req, ct));

    [HttpGet("{number}/statement")]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> Statement(string number, [FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => Ok(await _service.GetStatementAsync(number, from, to, ct));
}
