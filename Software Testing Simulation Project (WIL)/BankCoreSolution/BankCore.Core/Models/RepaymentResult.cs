namespace BankCore.Core.Models;

public class RepaymentResult
{
    public decimal OutstandingBalance { get; set; }
    public Loan? Loan { get; set; }
    public string Status { get; set; } = string.Empty;
}
