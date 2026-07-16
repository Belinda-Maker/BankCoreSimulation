using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System;
using System.Collections.Generic;

namespace BankCore.Core.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepo;
    private readonly IAccountRepository _accountRepo;
    private readonly IValidationService _validationService;
    private readonly IAuditService _auditService;

    public LoanService(
    ILoanRepository loanRepo,
    IAccountRepository accountRepo,
    IValidationService validationService,
    IAuditService auditService)
    {
        _loanRepo = loanRepo;
        _accountRepo = accountRepo;
        _validationService = validationService;
        _auditService = auditService;
    }

    // UI-friendly overload used by MainMenu
    public OperationResult<Loan> ApplyForLoan(int accountId, LoanType loanType, decimal amount, int termMonths, decimal annualRate, decimal monthlyIncome, decimal existingMonthlyDebt, int creditScore)
    {
        var application = new LoanApplication
        {
            AccountId = accountId,
            Amount = amount,
            TermMonths = termMonths
        };
        var res = ApplyForLoan(application);
        if (!res.IsSuccess) return res;

        var loan = res.Data!;
        loan.Type = loanType;
        loan.InterestRate = annualRate;
        loan.TermMonths = termMonths;
        loan.LoanReference = $"LN-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        // compute monthly instalment using annuity formula
        decimal monthlyPayment;
        decimal r = annualRate / 12m;
        int n = termMonths;
        if (r == 0)
            monthlyPayment = amount / n;
        else
        {
            double rd = (double)r;
            double denom = 1 - Math.Pow(1 + rd, -n);
            monthlyPayment = (decimal)((double)amount * (rd / denom));
        }
        loan.MonthlyInstalment = Math.Round(monthlyPayment, 2);
        loan.PrincipalAmount = amount;
        loan.Balance = amount;
        _loanRepo.Update(loan);

        return OperationResult<Loan>.Success(loan, "Loan application submitted");
    }

    public OperationResult<Loan> ApplyForLoan(LoanApplication application)
    {
        if (!_validationService.IsValidAmount(application.Amount))
            return OperationResult<Loan>.Failure("Invalid loan amount");

        var loan = new Loan
        {
            AccountId = application.AccountId,
            Amount = application.Amount,
            InterestRate = 10.5m,
            TermMonths = application.TermMonths,
            Status = LoanStatus.Pending,
            ApplicationDate = DateTime.UtcNow
        };

        _loanRepo.Add(loan);
        _auditService.Log("LoanApplication", application.AccountId.ToString(), $"Applied for {application.Amount}", loan.Id.ToString(), true, "");

        return OperationResult<Loan>.Success(loan, "Loan application submitted");
    }

    public OperationResult<bool> ApproveLoan(string loanReference, string approvedBy)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<bool>.Failure("Loan not found");
        if (loan.Status != LoanStatus.Pending)
            return OperationResult<bool>.Failure("Loan is not in a state that can be approved.");

        loan.Status = LoanStatus.Approved;
        loan.ApprovalDate = DateTime.UtcNow;
        _loanRepo.Update(loan);
        _auditService.Log("LOAN_APPROVED", approvedBy, $"Loan {loanReference} approved", loan.LoanReference, true, string.Empty);

        // Disburse immediately after approval as the UI expects approve+disburse
        var disburseResult = DisburseLoan(loan.LoanReference, approvedBy);
        if (!disburseResult.IsSuccess)
            return OperationResult<bool>.Failure($"Loan approved but disbursement failed: {disburseResult.Message}");

        return OperationResult<bool>.Success(true, "Loan approved and disbursed");
    }

    public OperationResult<bool> DisburseLoan(string loanReference, string disbursedBy)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<bool>.Failure("Loan not found");
        if (loan.Status != LoanStatus.Approved) return OperationResult<bool>.Failure("Loan must be Approved before disbursement.");

        // Set loan active and record disbursement
        loan.Status = LoanStatus.Active;
        loan.DisbursementDate = DateTime.UtcNow;
        if (loan.Balance <= 0) loan.Balance = loan.PrincipalAmount > 0 ? loan.PrincipalAmount : loan.Amount;
        _loanRepo.Update(loan);
        _auditService.Log("LOAN_DISBURSED", disbursedBy, $"Loan {loanReference} disbursed.", loan.LoanReference, true, string.Empty);
        return OperationResult<bool>.Success(true, "Loan disbursed");
    }

    public OperationResult<bool> ApproveLoan(int loanId)
    {
        var loan = _loanRepo.GetById(loanId);
        if (loan == null) return OperationResult<bool>.Failure("Loan not found");

        loan.Status = LoanStatus.Approved;
        loan.ApprovalDate = DateTime.UtcNow;
        _loanRepo.Update(loan);

        return OperationResult<bool>.Success(true, "Loan approved");
    }

    public OperationResult<bool> RejectLoan(string loanReference, string reason, string rejectedBy)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<bool>.Failure("Loan not found");
        loan.Status = LoanStatus.Rejected;
        loan.RejectionReason = reason;
        _loanRepo.Update(loan);
        _auditService.Log("LOAN_REJECTED", rejectedBy, $"Loan {loanReference} rejected: {reason}", loan.LoanReference, true, string.Empty);
        return OperationResult<bool>.Success(true, "Loan rejected");
    }

    public OperationResult<bool> RejectLoan(int loanId, string reason)
    {
        var loan = _loanRepo.GetById(loanId);
        if (loan == null) return OperationResult<bool>.Failure("Loan not found");

        loan.Status = LoanStatus.Rejected;
        loan.RejectionReason = reason;
        _loanRepo.Update(loan);

        return OperationResult<bool>.Success(true, "Loan rejected");
    }

    public OperationResult<List<Loan>> GetUserLoans(int accountId)
    {
        var loans = _loanRepo.GetByAccountId(accountId);
        return OperationResult<List<Loan>>.Success(loans);
    }

    public OperationResult<List<RepaymentInstallment>> GenerateRepaymentSchedule(string loanReference)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<List<RepaymentInstallment>>.Failure("Loan not found");

        var installments = new List<RepaymentInstallment>();
        decimal balance = loan.PrincipalAmount;
        decimal monthlyRate = loan.InterestRate / 12m;
        int n = loan.TermMonths;
        decimal payment = loan.MonthlyInstalment > 0 ? loan.MonthlyInstalment : (monthlyRate == 0 ? loan.PrincipalAmount / n : loan.PrincipalAmount * (monthlyRate / (1 - (decimal)Math.Pow(1 + (double)monthlyRate, -n))));

        for (int i = 1; i <= n; i++)
        {
            decimal interest = Math.Round(balance * monthlyRate, 2);
            decimal principal = Math.Round(payment - interest, 2);
            if (i == n) principal = balance; // last payment adjusts
            decimal opening = balance;
            balance = Math.Round(balance - principal, 2);
            decimal closing = balance;
            installments.Add(new RepaymentInstallment
            {
                InstallmentNumber = i,
                DueDate = DateTime.UtcNow.AddMonths(i),
                OpeningBalance = opening,
                PrincipalPortion = principal,
                InterestPortion = interest,
                ClosingBalance = closing
            });
        }

        return OperationResult<List<RepaymentInstallment>>.Success(installments);
    }

    public OperationResult<RepaymentResult> ProcessRepayment(string loanReference, decimal amount, string processedBy)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<RepaymentResult>.Failure("Loan not found");
        if (amount <= 0) return OperationResult<RepaymentResult>.Failure("Invalid amount");

        loan.Balance = Math.Max(0, loan.Balance - amount);
        if (loan.Balance == 0) loan.Status = LoanStatus.PaidOff;
        _loanRepo.Update(loan);
        _auditService.Log("LOAN_REPAYMENT", processedBy, $"Repayment of R{amount:F2} for {loanReference}", loan.LoanReference, true, string.Empty);

        var result = new RepaymentResult { OutstandingBalance = loan.Balance, Loan = loan, Status = loan.Status.ToString() };
        return OperationResult<RepaymentResult>.Success(result);
    }

    public OperationResult<decimal> CalculateSettlementAmount(string loanReference)
    {
        var loan = _loanRepo.GetByReference(loanReference);
        if (loan == null) return OperationResult<decimal>.Failure("Loan not found");
        // simplistic settlement: outstanding balance
        return OperationResult<decimal>.Success(loan.Balance);
    }
}
