namespace BankingEntities.Entities;

public class LoanPayment
{
    public int LoanPaymentId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public int LoanId { get; set; }
    public Loan Loan { get; set; } = null!;
}