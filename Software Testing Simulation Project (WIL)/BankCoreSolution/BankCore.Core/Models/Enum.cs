namespace BankCore.Core.Models;

public enum LoanStatus
{
    Pending,
    Approved,
    Rejected,
    Active,
    PaidOff,
    Defaulted
}

public enum UserRole
{
    Admin,
    Manager,
    Teller,
    Auditor
}
