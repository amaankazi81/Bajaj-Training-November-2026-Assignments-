namespace BankingEntities.Entities;

public class Card
{
    public int CardId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string CardType { get; set; } = "Debit";
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;

    public int BankAccountId { get; set; }
    public BankAccount BankAccount { get; set; } = null!;
}
