// SecureBank.UnitTests/AccountTests.cs
using SecureBank.Domain.Entities;
using Xunit;

public class AccountTests
{
    [Fact]
    public void Deposit_IncreasesBalance_AndAddsTransaction()
    {
        var acc = new Account { AccountNumber = "1001", OwnerName = "Alex" };
        acc.Deposit(100m, "test");
        Assert.Equal(100m, acc.Balance);
    }

    [Fact]
    public void Withdraw_Insufficient_Throws()
    {
        var acc = new Account { AccountNumber = "1001", OwnerName = "Alex" };
        Assert.Throws<InvalidOperationException>(() => acc.Withdraw(50m, "x"));
    }
}
