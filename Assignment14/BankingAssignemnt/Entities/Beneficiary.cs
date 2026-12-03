namespace BankingEntities.Entities;

public class Beneficiary
{
    public int BeneficiaryId { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string BeneficiaryAccountNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
}