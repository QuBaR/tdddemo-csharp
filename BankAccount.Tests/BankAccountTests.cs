namespace BankAccount.Tests;

public class BankAccountTests
{
    [Fact]
    public void Deposit_PositiveAmount_IncreasesBalance()
    {
        // Arrange
        var account = new BankAccount();
        decimal depositAmount = 100m;

        // Act
        account.Deposit(depositAmount);

        // Assert
        Assert.Equal(100m, account.Balance);
    }
}
