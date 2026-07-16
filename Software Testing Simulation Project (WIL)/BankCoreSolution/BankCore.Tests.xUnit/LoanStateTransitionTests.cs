using Xunit;
using Moq;
using BankCore.Core.Models;
using BankCore.Core.Interfaces;
using BankCore.Core.Services;

namespace BankCore.Tests.xUnit;

public class LoanStateTransitionTests
{
    [Theory]
    [InlineData(LoanStatus.Pending, "Approve", LoanStatus.Active)]
    [InlineData(LoanStatus.Approved, "Disburse", LoanStatus.Active)]
    [InlineData(LoanStatus.Active, "Settle", LoanStatus.PaidOff)]
    public void ValidTransitions_ShouldSucceed(LoanStatus start, string action, LoanStatus expected)
    {
        var loan = new Loan { LoanReference = "LT1", Status = start, Balance = 100m };
        var loanRepo = new Mock<ILoanRepository>();
        loanRepo.Setup(r => r.GetByReference("LT1")).Returns(loan);
        var svc = new LoanService(loanRepo.Object, Mock.Of<IAccountRepository>(), Mock.Of<IValidationService>(), Mock.Of<IAuditService>());

        if (action == "Approve")
        {
            var res = svc.ApproveLoan("LT1", "tester");
            Assert.True(res.IsSuccess);
        }
        else if (action == "Disburse")
        {
            var res = svc.DisburseLoan("LT1", "tester");
            Assert.True(res.IsSuccess);
        }
        else if (action == "Settle")
        {
            var res = svc.ProcessRepayment("LT1", loan.Balance, "tester");
            Assert.True(res.IsSuccess);
        }

        Assert.Equal(expected, loan.Status);
    }

    [Theory]
    [InlineData(LoanStatus.Pending, "Disburse")]
    [InlineData(LoanStatus.Active, "Approve")]
    [InlineData(LoanStatus.PaidOff, "Disburse")]
    public void InvalidTransitions_ShouldFail(LoanStatus start, string action)
    {
        var loan = new Loan { LoanReference = "LT2", Status = start, Balance = 100m };
        var loanRepo = new Mock<ILoanRepository>();
        loanRepo.Setup(r => r.GetByReference("LT2")).Returns(loan);
        var svc = new LoanService(loanRepo.Object, Mock.Of<IAccountRepository>(), Mock.Of<IValidationService>(), Mock.Of<IAuditService>());

        if (action == "Approve")
        {
            var res = svc.ApproveLoan("LT2", "tester");
            Assert.False(res.IsSuccess);
        }
        else if (action == "Disburse")
        {
            var res = svc.DisburseLoan("LT2", "tester");
            Assert.False(res.IsSuccess);
        }
        else if (action == "Settle")
        {
            var res = svc.ProcessRepayment("LT2", loan.Balance, "tester");
            Assert.False(res.IsSuccess);
        }
    }
}
