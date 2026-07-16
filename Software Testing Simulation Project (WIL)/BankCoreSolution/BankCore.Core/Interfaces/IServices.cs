namespace BankCore.Core.Interfaces;

using BankCore.Core;
using BankCore.Core.Models;
using System.Collections.Generic;

public interface IAccountService
{
    OperationResult<Account> CreateAccount(string ownerName, string ownerIdNumber, AccountType type, decimal initialDeposit, string branchCode);
    OperationResult<Account> UpdateAccount(int accountId, string ownerName, string branchCode);
    OperationResult<Account> CloseAccount(int accountId, string requestedBy);
    OperationResult<bool> SetDormant(int accountId);
    OperationResult<bool> ReactivateAccount(int accountId, decimal reactivationDeposit);
    OperationResult<Account> GetAccount(int accountId);
    OperationResult<Account> GetAccountByNumber(string accountNumber);
    OperationResult<List<Account>> GetAccountsByOwner(string idNumber);
}

public interface ITransactionService
{
    OperationResult<Transaction> Deposit(int accountId, decimal amount, string description, string processedBy);
    OperationResult<Transaction> Withdraw(int accountId, decimal amount, string description, string processedBy);
    OperationResult<Transaction> Transfer(int fromAccountId, int toAccountId, decimal amount, string description, string processedBy);
    OperationResult<Transaction> ReverseTransaction(string transactionReference, string reason, string processedBy);
    OperationResult<List<Transaction>> GetTransactionHistory(int accountId, DateTime? from = null, DateTime? to = null);
}

public interface ILoanService
{
    OperationResult<Loan> ApplyForLoan(LoanApplication application);
    // UI-friendly overload
    OperationResult<Loan> ApplyForLoan(int accountId, LoanType loanType, decimal amount, int termMonths, decimal annualRate, decimal monthlyIncome, decimal existingMonthlyDebt, int creditScore);
    OperationResult<bool> ApproveLoan(string loanReference, string approvedBy);
    OperationResult<bool> RejectLoan(string loanReference, string reason, string rejectedBy);
    OperationResult<List<RepaymentInstallment>> GenerateRepaymentSchedule(string loanReference);
    OperationResult<RepaymentResult> ProcessRepayment(string loanReference, decimal amount, string processedBy);
    OperationResult<decimal> CalculateSettlementAmount(string loanReference);
}

// IInterestCalculator and IReportingService are defined in their own files.
