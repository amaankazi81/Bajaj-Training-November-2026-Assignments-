namespace BankingEntities.Entities;

public class Branch
{
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
}
