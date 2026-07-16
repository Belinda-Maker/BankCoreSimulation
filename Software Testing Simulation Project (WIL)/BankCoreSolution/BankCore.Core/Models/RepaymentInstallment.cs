namespace BankCore.Core.Models;

using System;

public class RepaymentInstallment
{
    public int InstallmentNumber { get; set; }
    public DateTime DueDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal PrincipalPortion { get; set; }
    public decimal InterestPortion { get; set; }
    public decimal ClosingBalance { get; set; }
}
