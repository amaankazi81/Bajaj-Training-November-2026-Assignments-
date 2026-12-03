namespace BankingEntities.Entities;

public class AccountType
{
    public int AccountTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public decimal InterestRate { get; set; }
    public decimal MinimumBalance { get; set; }

    public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
}
