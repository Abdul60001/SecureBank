using SecureBank.Application.DTOs;

public interface IAccountService
{
    Task<AccountDto> CreateAsync(CreateAccountRequest request, CancellationToken ct);
    Task<IAccountServiceDto> GetByNumberAsync(string accountNUmber, CancellationToken ct);
    Task<TransactionDto> TransforAsync(TransferRequest request, CancellationToken ct);
    Task<IReadOnlyList<TransactionDto>> GetStatementAsync(string accountNumber, DateTime from, DateTime to, CancellationToken ct);

}

