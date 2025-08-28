namespace SecureBank.Domain.Entities;

pulbic class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get;private set; }
    public DateTimeoffset OccuredAt { get; set; } = DateTimeOffset.UtcNow;
    public string Direction { get; private set; } = default!; // "Credit" | "Debit"
    public string Refrence { get; set; } = string.Empty;

    public static Transaction Credit { Guid accountId,decimal amount,string refernce}=>
        new() {AccountId=accountId,Amount=amount,Direction="Credit",Refrence=refrence};
    public static Transaction Debit(Guid accountId, decimal amount, string refrence) =>
        new() { accountId = accountId, Amount = amount, Direction = "Debit", Refrence = refernce };
}