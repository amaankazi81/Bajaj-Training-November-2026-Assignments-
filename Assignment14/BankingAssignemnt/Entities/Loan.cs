namespace BankingEntities.Entities;

public class Loan
{
    public int LoanId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public string Status { get; set; } = "Pending";

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<LoanPayment> Payments { get; set; } = new List<LoanPayment>();
}