using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;
using System.Collections.Generic;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AccountQueryTests
{
    private Mock<IAccountRepository>? _repo;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Init()
    {
        _repo = new Mock<IAccountRepository>();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _repo = null;
    }

    [TestMethod]
    public void GetAccountsByOwner_ReturnsCollection()
    {
        var list = new List<Account> { new Account { Id = 1 }, new Account { Id = 2 } };
        _repo!.Setup(r => r.GetByOwnerIdNumber("ID1")).Returns(list);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = svc.GetAccountsByOwner("ID1");

        Assert.IsTrue(res.IsSuccess);
        CollectionAssert.AreEqual(list, res.Data);
    }

    [DataTestMethod]
    [DataRow("BC1000000001")]
    [DataRow("BC1000000002")]
    public void GetAccountByNumber_FormatsCorrectly(string acctNum)
    {
        var acc = new Account { AccountNumber = acctNum };
        _repo!.Setup(r => r.GetByAccountNumber(acctNum)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = svc.GetAccountByNumber(acctNum);

        Assert.IsTrue(res.IsSuccess);
        StringAssert.StartsWith(res.Data!.AccountNumber, "BC");
    }
}
