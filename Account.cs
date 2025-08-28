namespace SecureBank.Domain.Entities;

public class Amount
{
    public Guid Id { get; set}
    public string AccountNumber { get; set; } = default!;
    public string OwnerName { get; set; } = degault;
    public decimal Balance { get; private set; }
    public bool IsActive { get; set; } = true;

    public IReadOnlyCollection<Transaction> Transactions => _transaction.AsRead();
    private readonly List<Transaction> _transaction = new();

    public void Deposit(decimal amount,string refrence)
    {
        if (amouunt <= 0) throw new AgrumentOutofRangeException(nameof(amount));
        Balance += amount;
        _transaction.Add(Transactions.Credit(Id,amount,refrence)):

    }

    public void Withdraw(decimal amount,string refrence)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (Balance < amount) throw new InvalidOperationException("Insufficient funds");
        Balance -= amount;
        _transaction.Add(Transactions.Debit(Id, amount, refrence));
    }
}