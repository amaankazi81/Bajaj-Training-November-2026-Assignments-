namespace Assignment5;

public delegate void WithdrawalNotification(string message);
internal class ATM
{
    public decimal Balance { get; set; } = 1000m;

    public event WithdrawalNotification? OnWithdrawal;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            OnWithdrawal?.Invoke($"Deposit Failed! Invalid Deposit amount.");
        }
        else
        {
            Balance += amount;
        OnWithdrawal?.Invoke($"Deposit Successfull! Amount: Rs. {amount}." +
                             $"Balance: Rs. {Balance}");
        }
    }

    public void Withdraw(decimal amount)
    {
        Console.WriteLine("\nProcessing Withdrawal...");

        if (amount <= 0)
        {
            OnWithdrawal?.Invoke("Withdrawal Failed! Invalid Withdrawal amount.");
        }
        else if (amount > Balance)
        {
            OnWithdrawal?.Invoke("Withdrawal Failed! Insufficient funds.");
        }
        else
        {
            Balance -= amount;
            OnWithdrawal?.Invoke($"Withdrawal Successful! Amount: Rs. {amount}. " +
                                 $"Balance: Rs. {Balance}");
        }
    }

    public void CheckBalance()
    {
        Console.WriteLine($"Available Balance: Rs. {Balance}");
    }
}