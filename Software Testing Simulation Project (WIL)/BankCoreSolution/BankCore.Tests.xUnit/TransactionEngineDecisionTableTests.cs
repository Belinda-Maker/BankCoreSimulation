using Xunit;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.xUnit;

public class TransactionEngineDecisionTableTests
{
    [Theory]
    [InlineData(true, true, true, true)] // C1: Approve
    [InlineData(true, true, false, false)] // C2: Reject
    [InlineData(true, false, true, false)] // C3: Reject
    [InlineData(true, false, false, false)]// C4: Reject
    [InlineData(false, true, true, false)] // C5: Reject
    [InlineData(false, true, false, false)]// C6: Reject
    [InlineData(false, false, true, false)]// C7: Reject
    [InlineData(false, false, false, false)]// C8: Reject
    public void ProcessTransaction_DecisionTable_ShouldReturnExpected(bool accountValid, bool amountValid, bool dailyLimitOk, bool expected)
    {
        var mockRepo = new Moq.Mock<IAccountRepository>();

        var account = new Account
        {
            Id = 1,
            Status = accountValid ? AccountStatus.Active : AccountStatus.Closed,
            Balance = amountValid ? 100m : 0m,
            DailyWithdrawnToday = dailyLimitOk ? 0m : 10000m,
            DailyWithdrawalLimit = 500m
        };

        mockRepo.Setup(r => r.GetById(1)).Returns(account);

        var svc = new BankCore.Core.Services.TransactionService(mockRepo.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IValidationService>(), Mock.Of<IAuditService>());

        var result = svc.Withdraw(1, 10m, "DT", "tester");

        Assert.Equal(expected, result.IsSuccess);
    }
}
