namespace BankCore.Core.Models;

public class LoanApplication
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
}