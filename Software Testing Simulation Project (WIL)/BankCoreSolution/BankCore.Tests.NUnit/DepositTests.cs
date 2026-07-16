using NUnit.Framework;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using BankCore.Core.Services;
using System.Collections.Generic;

namespace BankCore.Tests.NUnit;

[TestFixture]
[Category("TransactionEngine")]
public class DepositTests
{
    private Mock<IAccountRepository>? _acctRepo;
    private Mock<ITransactionRepository>? _txnRepo;
    private Mock<IAuditService>? _audit;

    [OneTimeSetUp]
    public void OneTime() { }

    [SetUp]
    public void Setup()
    {
        _acctRepo = new Mock<IAccountRepository>();
        _txnRepo = new Mock<ITransactionRepository>();
        _audit = new Mock<IAuditService>();
    }

    [TearDown]
    public void TearDown() { _acctRepo = null; _txnRepo = null; _audit = null; }

    [Test]
    [TestCase(500.00, 200.00, 700.00)]
    [TestCase(0.00, 0.01, 0.01)]
    public void Deposit_ValidAmounts_UpdateBalance(decimal start, decimal deposit, decimal expected)
    {
        var acc = new Account { Id = 1, Balance = start, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(1)).Returns(acc);

        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
        var res = svc.Deposit(1, deposit, "test", "tester");

        Assert.That(res.IsSuccess, Is.True);
        Assert.That(acc.Balance, Is.EqualTo(expected));
        _txnRepo.Verify(r => r.Add(It.IsAny<Transaction>()), Times.Once);
    }

    [Test]
    public void Deposit_NegativeAmount_Fails()
    {
        var acc = new Account { Id = 2, Balance = 100m, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(2)).Returns(acc);
        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
        var res = svc.Deposit(2, -10m, "t", "tester");
        Assert.That(res.IsSuccess, Is.False);
    }

    [Test]
    [TestCaseSource(nameof(AmountTestCases))]
    public void Deposit_Batch(decimal start, decimal deposit)
    {
        var acc = new Account { Id = 3, Balance = start, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(3)).Returns(acc);
        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, Mock.Of<IValidationService>(), _audit!.Object);
        var res = svc.Deposit(3, deposit, "t", "tester");
        Assert.That(res.IsSuccess, Is.True);
    }

    static object[] AmountTestCases = new object[] { new object[] { 0m, 100m }, new object[] { 100m, 200m } };
}
