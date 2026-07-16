namespace BankCore.Core.Models;

public class Transaction
{
    public int Id { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public int AccountId { get; set; } // Who sent / who withdrew
    public int? TargetAccountId { get; set; } // Who received - null for Deposit/Withdrawal
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Completed;
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; } // For opening balance calc
    public decimal BalanceAfter { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow; // When it happened
    public string Description { get; set; } = string.Empty; // Optional but useful
    public string ProcessedBy { get; set; } = string.Empty;
    public string? ReversalReference { get; set; }
}