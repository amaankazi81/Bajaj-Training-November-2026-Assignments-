namespace BankingEntities.Entities;

public class Transaction
{
    public int TransactionId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionType { get; set; } = string.Empty; // Deposit, Withdrawal, Transfer
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }

    public int BankAccountId { get; set; }
    public BankAccount BankAccount { get; set; } = null!;
}
