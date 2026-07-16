using Xunit;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.xUnit;

public class LoanProcessingTests
{
    [Theory]
    [InlineData(10000, 0.05, 36)]
    [InlineData(5000, 0.07, 24)]
    [InlineData(20000, 0.04, 60)]
    public void RepaymentSchedule_Basic(decimal principal, double rate, int months)
    {
        var loanRepoMock = new Mock<ILoanRepository>();
        var acctRepoMock = new Mock<IAccountRepository>();
        var svc = new LoanService(loanRepoMock.Object, acctRepoMock.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());

        // Create a loan and seed repository behaviour
        var loan = new Loan { LoanReference = "L1", PrincipalAmount = principal, InterestRate = (decimal)rate, TermMonths = months, MonthlyInstalment = 0m };
        loanRepoMock.Setup(r => r.GetByReference(It.IsAny<string>())).Returns(loan);

        var scheduleResult = svc.GenerateRepaymentSchedule("L1");

        Assert.True(scheduleResult.IsSuccess);
        var installments = scheduleResult.Data!;
        Assert.NotEmpty(installments);
        decimal sumPrincipal = installments.Sum(i => i.PrincipalPortion);
        Assert.InRange(sumPrincipal, (decimal)principal - 1m, (decimal)principal + 1m);
    }
}
