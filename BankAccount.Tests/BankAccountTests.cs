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

    [Fact]
    public void Deposit_MultipleDeposits_AccumulatesBalance()
    {
        // Arrange
        var account = new BankAccount();

        // Act
        account.Deposit(100m);
        account.Deposit(50m);
        account.Deposit(25m);

        // Assert
        Assert.Equal(175m, account.Balance);
    }

    [Fact]
    public void Deposit_NegativeAmount_ThrowsException()
    {
        // Arrange
        var account = new BankAccount();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Deposit(-50m));
    }

    [Fact]
    public void NewAccount_HasZeroBalance()
    {
        // Arrange & Act
        var account = new BankAccount();

        // Assert
        Assert.Equal(0m, account.Balance);
    }
}
