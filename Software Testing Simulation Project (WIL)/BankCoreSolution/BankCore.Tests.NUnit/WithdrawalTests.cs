using NUnit.Framework;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.NUnit;

[TestFixture]
[Category("TransactionEngine")]
public class WithdrawalTests
{
    private Mock<IAccountRepository>? _acctRepo;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        // expensive seed operations could go here
    }

    [SetUp]
    public void Setup()
    {
        _acctRepo = new Mock<IAccountRepository>();
    }

    [TearDown]
    public void TearDown()
    {
        _acctRepo = null;
    }

    [TestCase(100.0, true)]
    [TestCase(0.0, false)]
    [TestCase(50.0, true)]
    public void Withdraw_BasicCases(decimal balance, bool expectSuccess)
    {
        var account = new Account { Id = 1, Balance = (decimal)balance, Status = AccountStatus.Active, DailyWithdrawalLimit = 1000m };
        _acctRepo!.Setup(r => r.GetById(1)).Returns(account);

        var txnSvc = new BankCore.Core.Services.TransactionService(_acctRepo.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = txnSvc.Withdraw(1, 10m, "test", "tester");

        Assert.That(res.IsSuccess, Is.EqualTo(expectSuccess));
    }

    static object[] DecisionTableData = new object[] {
        new object[]{ true, true, true, true },
        new object[]{ true, true, false, false },
        new object[]{ true, false, true, false },
        new object[]{ true, false, false, false },
        new object[]{ false, true, true, false },
        new object[]{ false, true, false, false },
        new object[]{ false, false, true, false },
        new object[]{ false, false, false, false }
    };

    [Test, TestCaseSource(nameof(DecisionTableData))]
    public void ProcessTransaction_DecisionTable(bool isActive, bool hasFunds, bool withinLimit, bool expected)
    {
        // This test mirrors the DecisionTable_ProcessTransaction.md expectations
        var acct = new Account
        {
            Id = 2,
            Status = isActive ? AccountStatus.Active : AccountStatus.Closed,
            Balance = hasFunds ? 100m : 0m,
            DailyWithdrawnToday = withinLimit ? 0m : 1000m,
            DailyWithdrawalLimit = 500m
        };
        _acctRepo!.Setup(r => r.GetById(2)).Returns(acct);

        var svc = new BankCore.Core.Services.TransactionService(_acctRepo.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = svc.Withdraw(2, 10m, "dt", "tester");

        Assert.That(res.IsSuccess, Is.EqualTo(expected));
    }
}
