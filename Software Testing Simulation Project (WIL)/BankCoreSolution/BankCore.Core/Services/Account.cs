namespace BankCore.Core.Models;

public class Account
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerIdNumber { get; set; } = string.Empty;
    public AccountType Type { get; set; } = AccountType.Savings;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public decimal DailyWithdrawalLimit { get; set; } 
    public DateTime DateOpened { get; set; } = DateTime.UtcNow;
    public DateTime LastActivityDate { get; set; } = DateTime.UtcNow; 
    public string BranchCode { get; set; } = string.Empty; 
    public decimal DailyWithdrawnToday { get; set; }
    public DateTime? DateClosed { get; set; }
}