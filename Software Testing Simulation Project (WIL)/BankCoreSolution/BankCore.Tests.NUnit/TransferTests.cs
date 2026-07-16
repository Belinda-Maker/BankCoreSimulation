using NUnit.Framework;
using Moq;
using BankCore.Core.Services;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.NUnit;

[TestFixture]
[Category("TransactionEngine")]
public class TransferTests
{
    private Mock<IAccountRepository>? _acctRepo;
    private Mock<ITransactionRepository>? _txnRepo;
    private Mock<IValidationService>? _validator;
    private Mock<IAuditService>? _audit;

    [SetUp]
    public void Setup()
    {
        _acctRepo = new Mock<IAccountRepository>();
        _txnRepo = new Mock<ITransactionRepository>();
        _validator = new Mock<IValidationService>();
        _audit = new Mock<IAuditService>();
    }

    [TearDown]
    public void TearDown() { _acctRepo = null; _txnRepo = null; _validator = null; _audit = null; }

    [Test]
    public void Transfer_Valid_UpdatesBothAccountsAndCreatesTransaction()
    {
        var from = new Account { Id = 1, Balance = 1000m, Status = AccountStatus.Active, DailyWithdrawalLimit = 5000m };
        var to = new Account { Id = 2, Balance = 100m, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(1)).Returns(from);
        _acctRepo.Setup(r => r.GetById(2)).Returns(to);

        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, _validator!.Object, _audit!.Object);
        var res = svc.Transfer(1, 2, 300m, "t", "tester");

        Assert.That(res.IsSuccess, Is.True);
        Assert.That(from.Balance, Is.EqualTo(700m));
        Assert.That(to.Balance, Is.EqualTo(400m));
        _acctRepo.Verify(r => r.Update(It.Is<Account>(a => a.Id == 1)), Times.Once);
        _acctRepo.Verify(r => r.Update(It.Is<Account>(a => a.Id == 2)), Times.Once);
        _txnRepo.Verify(r => r.Add(It.IsAny<Transaction>()), Times.Once);
        _audit.Verify(a => a.Log("TRANSFER", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), true, It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void Transfer_SameAccount_Fails()
    {
        var svc = new TransactionService(_acctRepo!.Object, _txnRepo!.Object, _validator!.Object, _audit!.Object);
        var res = svc.Transfer(1, 1, 100m, "t", "tester");
        Assert.That(res.IsSuccess, Is.False);
    }

    [Test]
    public void Transfer_DestinationNotFound_Fails()
    {
        var from = new Account { Id = 1, Balance = 200m, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(1)).Returns(from);
        _acctRepo.Setup(r => r.GetById(999)).Returns((Account?)null);
        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, _validator!.Object, _audit!.Object);
        var res = svc.Transfer(1, 999, 50m, "t", "tester");
        Assert.That(res.IsSuccess, Is.False);
    }

    [Test]
    public void Transfer_InsufficientFunds_Fails()
    {
        var from = new Account { Id = 1, Balance = 50m, Status = AccountStatus.Active };
        var to = new Account { Id = 2, Balance = 0m, Status = AccountStatus.Active };
        _acctRepo!.Setup(r => r.GetById(1)).Returns(from);
        _acctRepo.Setup(r => r.GetById(2)).Returns(to);
        var svc = new TransactionService(_acctRepo.Object, _txnRepo!.Object, _validator!.Object, _audit!.Object);
        var res = svc.Transfer(1, 2, 100m, "t", "tester");
        Assert.That(res.IsSuccess, Is.False);
    }
}
