using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BankCore.Core.Interfaces;
using BankCore.Core.Models;

namespace BankCore.Tests.MSTest;

[TestClass]
public class AccountClosureTests
{
    private Mock<IAccountRepository>? _repo;
    public TestContext? TestContext { get; set; }

    [TestInitialize]
    public void Init() => _repo = new Mock<IAccountRepository>();

    [TestCleanup]
    public void Cleanup() => _repo = null;

    [TestMethod]
    public void CloseAccount_WithZeroBalance_Succeeds()
    {
        var acc = new Account { Id = 10, Balance = 0m, Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(10)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        var res = svc.CloseAccount(10, "tester");

        Assert.IsTrue(res.IsSuccess);
        _repo.Verify(r => r.Update(It.Is<Account>(a => a.Status == AccountStatus.Closed)), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CloseAccount_WithPositiveBalance_Throws()
    {
        var acc = new Account { Id = 11, Balance = 100m, Status = AccountStatus.Active };
        _repo!.Setup(r => r.GetById(11)).Returns(acc);

        var svc = new BankCore.Core.Services.AccountService(_repo.Object, Mock.Of<IValidationService>(), Mock.Of<IAuditService>());
        // simulate the failure path by calling CloseAccount which returns failure — convert to exception for test
        var res = svc.CloseAccount(11, "tester");
        if (!res.IsSuccess) throw new InvalidOperationException(res.Message);
    }
}
