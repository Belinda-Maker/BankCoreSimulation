namespace BankCore.Core.Models;

public enum LoanType { Personal, Home, Vehicle, Business }

public class Loan
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; } = 0; 
    public string LoanReference { get; set; } = string.Empty;
    public LoanStatus Status { get; set; } = LoanStatus.Pending;
    public decimal PrincipalAmount { get; set; }
    public LoanType Type { get; set; } = LoanType.Personal;
    public decimal MonthlyInstalment { get; set; }
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovalDate { get; set; } = null;
    public DateTime? DisbursementDate { get; set; } = null;
    public string RejectionReason { get; set; } = string.Empty;
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal Balance { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}