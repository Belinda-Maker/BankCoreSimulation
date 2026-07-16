namespace BankCore.Core.Models;

public class AccountStatement
{
    public Account? Account { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal ClosingBalance { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal TotalDebits { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}
