// SecureBank.Application/Services/AccountService.cs
using Microsoft.EntityFrameworkCore;
using SecureBank.Application.DTOs;
using SecureBank.Domain.Entities;
using SecureBank.Infrastructure;

public class AccountService : IAccountService
{
    private readonly BankDbContext _db;

    public AccountService(BankDbContext db) => _db = db;

    public async Task<AccountDto> CreateAsync(CreateAccountRequest req, CancellationToken ct)
    {
        var acc = new Account { Id = Guid.NewGuid(), AccountNumber = req.AccountNumber, OwnerName = req.OwnerName };
        acc.Deposit(req.InitialDeposit, "Initial deposit");
        _db.Accounts.Add(acc);
        await _db.SaveChangesAsync(ct);
        return AccountDto.From(acc);
    }

    public async Task<AccountDto> GetByNumberAsync(string number, CancellationToken ct)
    {
        var acc = await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.AccountNumber == number, ct)
                  ?? throw new KeyNotFoundException("Account not found");
        return AccountDto.From(acc);
    }

    public async Task<TransactionDto> TransferAsync(TransferRequest req, CancellationToken ct)
    {
        using var tx = await _db.Database.BeginTransactionAsync(ct);

        var from = await _db.Accounts.FirstAsync(a => a.AccountNumber == req.FromAccount, ct);
        var to = await _db.Accounts.FirstAsync(a => a.AccountNumber == req.ToAccount, ct);

        from.Withdraw(req.Amount, $"Transfer to {to.AccountNumber} - {req.Reference}");
        to.Deposit(req.Amount, $"Transfer from {from.AccountNumber} - {req.Reference}");

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new TransactionDto { AccountNumber = from.AccountNumber, Amount = req.Amount, Direction = "Debit", Reference = req.Reference };
    }

    public async Task<IReadOnlyList<TransactionDto>> GetStatementAsync(string number, DateTime from, DateTime to, CancellationToken ct)
    {
        return await _db.Transactions
            .Where(t => t.Account.AccountNumber == number && t.OccurredAt >= from && t.OccurredAt <= to)
            .OrderByDescending(t => t.OccurredAt)
            .Select(t => new TransactionDto { AccountNumber = number, Amount = t.Amount, Direction = t.Direction, Reference = t.Reference, At = t.OccurredAt })
            .ToListAsync(ct);
    }
}
