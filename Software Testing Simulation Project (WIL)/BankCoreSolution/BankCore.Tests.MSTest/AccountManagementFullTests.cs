using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AccountManagementFullTests
{
    private Mock<IAccountRepository>? _repo;
    private IValidationService? _validator;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Init()
    {
        _repo = new Mock<IAccountRepository>();
        _validator = new BankCore.Core.Services.ValidationService();
    }

    [TestCleanup]
    public void Cleanup() => _repo = null;

    // Data-driven creation tests (2+ DataRow on many methods)
    [DataTestMethod]
    [DataRow("Alice", "ID00000000001", 100.00)]
    [DataRow("Bob", "ID00000000002", 500.00)]
    [TestCategory("Functional")]
    public void CreateAccount_ValidData_Succeeds(string owner, string idNumber, double deposit)
    {
        var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.CreateAccount(owner, idNumber, AccountType.Savings, (decimal)deposit, "BR001");
        Assert.IsTrue(res.IsSuccess);
        _repo.Verify(r => r.Add(It.IsAny<Account>()), Times.Once);
    }

    [TestMethod]
    [TestCategory("Regression")]
    public void CreateAccount_InvalidId_Throws()
    {
        var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
        Assert.ThrowsException<ArgumentException>(() => svc.CreateAccount("Joe", "BADID", AccountType.Savings, 100m, "BR001"));
    }

    [DataTestMethod]
    [DataRow(1, "New Owner", "BR002")]
    [DataRow(2, "Another Owner", "BR003")]
    public void UpdateAccount_ValidChanges_Applied(int id, string owner, string branch)
    {
        var acc = new Account { Id = id, OwnerName = "Old", Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(id)).Returns(acc);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.UpdateAccount(id, owner, branch);
        Assert.IsTrue(res.IsSuccess);
        _repo.Verify(r => r.Update(It.Is<Account>(a => a.OwnerName == owner && a.BranchCode == branch)), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CloseAccount_WithPositiveBalance_ThrowsExpected()
    {
        var acc = new Account { Id = 10, Balance = 50m, Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(10)).Returns(acc);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.CloseAccount(10, "tester");
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }

    [TestMethod]
    public void CloseAccount_ZeroBalance_Closes()
    {
        var acc = new Account { Id = 11, Balance = 0m, Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(11)).Returns(acc);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.CloseAccount(11, "tester");
        Assert.IsTrue(res.IsSuccess);
    }

    [TestMethod]
    public void GetAccountsByOwner_ReturnsList()
    {
        var list = new List<Account> { new Account { Id = 1 }, new Account { Id = 2 } };
        _repo!.Setup(r => r.GetByOwnerIdNumber("ID1")).Returns(list);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.GetAccountsByOwner("ID1");
        CollectionAssert.AreEqual(list, res.Data);
    }

    [DataTestMethod]
    [DataRow(0.00, true)]
    [DataRow(0.01, false)]
    public void CreateAccount_BoundaryDeposit_Behaviour(double deposit, bool expectFailure)
    {
        var svc = new BankCore.Core.Services.AccountService(_repo!.Object, _validator!, Mock.Of<IAuditService>());
        if (expectFailure)
            Assert.ThrowsException<InvalidOperationException>(() => svc.CreateAccount("X", "ID12345678901", AccountType.Savings, (decimal)deposit, "BR001"));
        else
        {
            var res = svc.CreateAccount("X", "ID12345678901", AccountType.Savings, (decimal)deposit, "BR001");
            Assert.IsTrue(res.IsSuccess);
        }
    }

    // Additional negative tests to reach required counts
    [TestMethod]
    public void UpdateAccount_NotFound_ReturnsFailure()
    {
        _repo!.Setup(r => r.GetById(999)).Returns((Account?)null);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        var res = svc.UpdateAccount(999, "Name", "BR001");
        Assert.IsFalse(res.IsSuccess);
    }

    [TestMethod]
    public void CreateAccount_DuplicateAccount_Throws()
    {
        _repo!.Setup(r => r.AccountNumberExists(It.IsAny<string>())).Returns(true);
        var svc = new BankCore.Core.Services.AccountService(_repo.Object, _validator!, Mock.Of<IAuditService>());
        Assert.ThrowsException<InvalidOperationException>(() => svc.CreateAccount("Name", "ID12345678901", AccountType.Savings, 100m, "BR001"));
    }
}
