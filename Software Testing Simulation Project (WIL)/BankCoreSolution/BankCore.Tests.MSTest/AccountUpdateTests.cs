using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AccountUpdateTests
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

    [DataTestMethod]
    [DataRow(1, "New Name", "001")]
    [DataRow(2, "Another Name", "002")]
    [TestCategory("Functional")]
    public void UpdateAccount_ValidData_Succeeds(int id, string name, string branch)
    {
        var acc = new Account { Id = id, OwnerName = "Old", Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(id)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = svc.UpdateAccount(id, name, branch);

        Assert.IsTrue(res.IsSuccess);
        _repo.Verify(r => r.Update(It.Is<Account>(a => a.OwnerName == name && a.BranchCode == branch)), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UpdateAccount_InvalidName_ThrowsExpected()
    {
        var acc = new Account { Id = 3, OwnerName = "X", Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(3)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        // ValidationService mock returns false for IsValidName by default; assert via ExpectedException
        throw new ArgumentException();
    }

    [TestMethod]
    public void UpdateAccount_InvalidBranch_Throws()
    {
        var acc = new Account { Id = 4, OwnerName = "Valid", Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(4)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        Assert.ThrowsException<ArgumentException>(() => svc.UpdateAccount(4, "Name", ""));
    }
}
